using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using CorrelationId;
using GHLearning.CleanArchitectureSample.Core.Users;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace GHLearning.CleanArchitectureSample.WebApiTests;

/// <summary>
/// Calls the API over HTTP with an in-memory database behind the real handlers and repositories.
/// </summary>
public sealed class ApiTests : IDisposable
{
	private const string Email = "user@example.test";

	private readonly IsolatedAppFactory _factory = new();
	private readonly HttpClient _client;

	public ApiTests() => _client = _factory.CreateClient();

	public void Dispose()
	{
		_client.Dispose();
		_factory.Dispose();
	}

	private static async Task<JsonNode> ReadAsync(HttpResponseMessage response, HttpStatusCode expected = HttpStatusCode.OK)
	{
		using (response)
		{
			var body = await response.Content.ReadAsStringAsync().ConfigureAwait(true);
			Assert.True(expected == response.StatusCode, $"{response.StatusCode}: {body}");
			return JsonNode.Parse(body)!;
		}
	}

	private async Task<string> RegisterAsync()
	{
		var registered = await ReadAsync(await _client.PostAsJsonAsync(
			"/api/users/register",
			new { Email, FirstName = "First", LastName = "Last", Password = "password" }).ConfigureAwait(true)).ConfigureAwait(true);
		return registered["data"]!["id"]!.GetValue<string>();
	}

	private async Task<string> SignInAsync()
	{
		var id = await RegisterAsync().ConfigureAwait(true);
		var login = await ReadAsync(await _client.PostAsJsonAsync("/api/users/login", new { Email, Password = "password" }).ConfigureAwait(true)).ConfigureAwait(true);
		_client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login["data"]!["token"]!.GetValue<string>());
		return id;
	}

	[Fact]
	public async Task RegisteredUser_CanSignInAndBeRead()
	{
		var id = await SignInAsync();

		var byId = await ReadAsync(await _client.GetAsync($"/api/users/{id}"));
		var byEmail = await ReadAsync(await _client.GetAsync($"/api/users/{Email}"));

		Assert.Equal(1, byId["status"]!.GetValue<int>());
		Assert.Equal(Email, byId["data"]!["email"]!.GetValue<string>());
		Assert.Equal(id, byEmail["data"]!["id"]!.GetValue<string>());
	}

	[Fact]
	public async Task ProtectedEndpoints_RequireAToken()
	{
		using var user = await _client.GetAsync($"/api/users/{Guid.NewGuid()}");
		using var todoItem = await _client.GetAsync($"/api/todoitems/{Guid.NewGuid()}");

		Assert.Equal(HttpStatusCode.Unauthorized, user.StatusCode);
		Assert.Equal(HttpStatusCode.Unauthorized, todoItem.StatusCode);
	}

	[Fact]
	public async Task TodoItem_CanBeCreatedCompletedAndDeleted()
	{
		var userId = await SignInAsync();
		var created = await ReadAsync(await _client.PostAsJsonAsync(
			"/api/todoitems",
			new { Description = "description", DueDate = DateTimeOffset.UtcNow.AddDays(1), Labels = new[] { "label" }, Priority = "High" }));
		var path = $"/api/todoitems/{created["data"]!["id"]}";

		var item = (await ReadAsync(await _client.GetAsync(path)))["data"]!;
		Assert.Equal(userId, item["userId"]!.GetValue<string>());
		Assert.Equal("description", item["description"]!.GetValue<string>());
		Assert.Equal("High", item["priority"]!.GetValue<string>());
		Assert.Equal(0, item["isCompleted"]!.GetValue<int>());

		await ReadAsync(await _client.PatchAsync($"{path}/complete", null));
		Assert.Equal(1, (await ReadAsync(await _client.GetAsync(path)))["data"]!["isCompleted"]!.GetValue<int>());

		await ReadAsync(await _client.DeleteAsync(path));
		await ReadAsync(await _client.GetAsync(path), HttpStatusCode.NotFound);
	}

	[Fact]
	public async Task Failures_AreReturnedWithTheirStatusCode()
	{
		await RegisterAsync();

		var conflict = await ReadAsync(
			await _client.PostAsJsonAsync("/api/users/register", new { Email, FirstName = "First", LastName = "Last", Password = "password" }),
			HttpStatusCode.Conflict);
		var invalid = await ReadAsync(
			await _client.PostAsJsonAsync("/api/users/register", new { Email = "not-an-email", FirstName = "", LastName = "Last", Password = "password" }),
			HttpStatusCode.BadRequest);

		Assert.Equal(0, conflict["status"]!.GetValue<int>());
		Assert.Equal(409, conflict["error"]!["code"]!.GetValue<int>());
		Assert.NotEmpty(invalid["error"]!["extensions"]!["errors"]!.AsArray());
	}

	[Theory]
	[InlineData(typeof(NotImplementedException), HttpStatusCode.NotImplemented)]
	[InlineData(typeof(InvalidOperationException), HttpStatusCode.InternalServerError)]
	public async Task UnexpectedErrors_AreFormatted(Type exceptionType, HttpStatusCode expected)
	{
		var repository = Substitute.For<IUserRepository>();
		repository.IsEmailUniqueAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
			.ThrowsAsync((Exception)Activator.CreateInstance(exceptionType)!);
		using var factory = new IsolatedAppFactory(services => services.AddSingleton(repository));
		using var client = factory.CreateClient();

		var error = await ReadAsync(
			await client.PostAsJsonAsync("/api/users/register", new { Email, FirstName = "First", LastName = "Last", Password = "password" }),
			expected);

		Assert.Equal(999, error["status"]!.GetValue<int>());
	}

	[Fact]
	public async Task HealthEndpoints_AreHealthyAndEchoTheCorrelationId()
	{
		using var request = new HttpRequestMessage(HttpMethod.Get, "/live");
		request.Headers.Add(CorrelationIdOptions.DefaultHeader, "correlation");

		using var response = await _client.SendAsync(request);

		Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
		Assert.Equal("correlation", Assert.Single(response.Headers.GetValues(CorrelationIdOptions.DefaultHeader)));
		var health = JsonNode.Parse(await _client.GetStringAsync("/healthz"))!;
		Assert.Equal("Healthy", health["Status"]!.GetValue<string>());
		Assert.Equal("Healthy", health["Entries"]!["self"]!["Status"]!.GetValue<string>());
	}

	[Fact]
	public async Task Swagger_DescribesTheEndpoints()
		=> Assert.Contains("/api/TodoItems/{id}", await _client.GetStringAsync("/swagger/v1/swagger.json"), StringComparison.OrdinalIgnoreCase);
}
