using GHLearning.CleanArchitectureSample.Infrastructure.Entities;
using GHLearning.CleanArchitectureSample.WebApi.Controllers.Users;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace GHLearning.CleanArchitectureSample.WebApiTests;

/// <summary>
/// Hosts the real startup pipeline in memory. Addresses point at unresolvable hosts and everything that would leave
/// the process is replaced or removed.
/// </summary>
public sealed class IsolatedAppFactory(Action<IServiceCollection>? configureServices = null) : WebApplicationFactory<UsersController>
{
	private readonly string _databaseName = Guid.NewGuid().ToString();

	protected override void ConfigureWebHost(IWebHostBuilder builder)
		=> builder
			.UseEnvironment("Development")
			.UseSetting("OtlpEndpointUrl", "http://otlp.invalid:4317/")
			.UseSetting("ConnectionStrings:MySql", "Server=mysql.invalid;Database=tests")
			.UseSetting("Jwt:Secret", "unit-test-signing-key-that-is-long-enough")
			.UseSetting("Jwt:Issuer", "issuer")
			.UseSetting("Jwt:Audience", "audience")
			.UseSetting("Jwt:ExpirationInMinutes", "5")
			.ConfigureTestServices(services =>
			{
				// Background services that would open connections: the OpenTelemetry exporters.
				foreach (var descriptor in services
					.Where(x => x.ServiceType == typeof(IHostedService) && (x.ImplementationType ?? x.ImplementationFactory?.Method.DeclaringType)?.Assembly.GetName().Name is { } name && (name.StartsWith("OpenTelemetry", StringComparison.Ordinal)))
					.ToArray())
				{
					services.Remove(descriptor);
				}

				services.RemoveAll<IDbContextOptionsConfiguration<SampleContext>>();
				services.ConfigureDbContext<SampleContext>(options => options
					.UseInMemoryDatabase(_databaseName)
					.ConfigureWarnings(x => x.Ignore(InMemoryEventId.TransactionIgnoredWarning)));
				configureServices?.Invoke(services);
			});
}
