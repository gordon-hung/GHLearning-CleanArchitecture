using System.Security.Claims;
using CorrelationId;
using CorrelationId.Abstractions;
using GHLearning.CleanArchitectureSample.Application.Abstractions.Authentication;
using GHLearning.CleanArchitectureSample.Core.TodoItems;
using GHLearning.CleanArchitectureSample.Core.Users;
using GHLearning.CleanArchitectureSample.Infrastructure.Authorization;
using GHLearning.CleanArchitectureSample.Infrastructure.TodoItems;
using GHLearning.CleanArchitectureSample.Infrastructure.Users;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;

namespace GHLearning.CleanArchitectureSample.InfrastructureTests.DependencyInjection;

/// <summary>
/// Builds the real container on an in-memory database.
/// </summary>
public sealed class ServiceCollectionExtensionsTest : IDisposable
{
	private readonly ServiceProvider _provider = new ServiceCollection()
		.AddLogging()
		.AddInfrastructure(
			(_, options) => options.UseInMemoryDatabase(nameof(ServiceCollectionExtensionsTest)),
			(options, _) =>
			{
				// TokenOptions is init-only, so it is filled the way configuration binding does.
				Set(options, "Secret", "unit-test-signing-key-that-is-long-enough");
				Set(options, "Issuer", "issuer");
				Set(options, "Audience", "audience");
				Set(options, "ExpirationInMinutes", 5);
			})
		.BuildServiceProvider();

	private static void Set(object options, string property, object value)
		=> options.GetType().GetProperty(property)!.SetValue(options, value);

	public void Dispose() => _provider.Dispose();

	private static ClaimsPrincipal CreateUser(Guid id, bool authenticated)
		=> new(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, id.ToString())], authenticated ? "test" : null));

	[Fact]
	public void AddInfrastructure_RegistersTheRepositories()
	{
		Assert.IsType<UserRepository>(_provider.GetRequiredService<IUserRepository>());
		Assert.IsType<TodoItemRepository>(_provider.GetRequiredService<ITodoItemRepository>());
	}

	[Fact]
	public async Task HealthChecks_AreHealthy()
	{
		var report = await _provider.GetRequiredService<HealthCheckService>().CheckHealthAsync();

		Assert.Equal(HealthStatus.Healthy, report.Status);
		Assert.Contains("self", report.Entries.Keys);
		Assert.Equal(2, report.Entries.Count);
	}

	[Fact]
	public async Task TokenProvider_CreatesATokenTheBearerOptionsAccept()
	{
		var userId = Guid.NewGuid();
		var user = new UserInfo(userId, "user@example.test", "First", "Last", "hash");

		var token = _provider.GetRequiredService<ITokenProvider>().Create(user);

		var parameters = _provider.GetRequiredService<IOptionsMonitor<JwtBearerOptions>>()
			.Get(JwtBearerDefaults.AuthenticationScheme)
			.TokenValidationParameters;
		var result = await new JsonWebTokenHandler().ValidateTokenAsync(token, parameters);
		Assert.True(result.IsValid, result.Exception?.Message);
		Assert.Equal(userId.ToString(), result.Claims[JwtRegisteredClaimNames.Sub]);
		Assert.Equal("user@example.test", result.Claims[JwtRegisteredClaimNames.Email]);
	}

	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public async Task Permission_IsGrantedToAuthenticatedUsersOnly(bool authenticated)
	{
		using var scope = _provider.CreateScope();
		var service = scope.ServiceProvider.GetRequiredService<IAuthorizationService>();
		var policy = new HasPermissionAttribute("users:access").Policy!;

		var first = await service.AuthorizeAsync(CreateUser(Guid.NewGuid(), authenticated), null, policy);
		var second = await service.AuthorizeAsync(CreateUser(Guid.NewGuid(), authenticated), null, policy);

		Assert.Equal(authenticated, first.Succeeded);
		Assert.Equal(authenticated, second.Succeeded);
	}

	[Fact]
	public void UserContext_ReadsTheUserIdFromTheRequest()
	{
		using var scope = _provider.CreateScope();
		var accessor = scope.ServiceProvider.GetRequiredService<IHttpContextAccessor>();
		var userContext = scope.ServiceProvider.GetRequiredService<IUserContext>();
		var userId = Guid.NewGuid();

		accessor.HttpContext = null;
		Assert.Throws<ApplicationException>(() => userContext.UserId);
		accessor.HttpContext = new DefaultHttpContext();
		Assert.Throws<ApplicationException>(() => userContext.UserId);
		accessor.HttpContext = new DefaultHttpContext { User = CreateUser(userId, authenticated: true) };
		Assert.Equal(userId, userContext.UserId);
	}

	[Fact]
	public void CorrelationId_PrefersTheHeaderThenTheItemThenANewId()
	{
		var provider = _provider.GetRequiredService<ICorrelationIdProvider>();
		var context = new DefaultHttpContext();

		Assert.True(Guid.TryParse(provider.GenerateCorrelationId(context), out _));
		context.Items[CorrelationIdOptions.DefaultHeader] = "from-item";
		Assert.Equal("from-item", provider.GenerateCorrelationId(context));
		context.Request.Headers[CorrelationIdOptions.DefaultHeader] = "from-header";
		Assert.Equal("from-header", provider.GenerateCorrelationId(context));
	}
}
