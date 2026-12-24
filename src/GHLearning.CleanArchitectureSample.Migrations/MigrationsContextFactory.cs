using GHLearning.CleanArchitectureSample.Migrations.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace GHLearning.CleanArchitectureSample.Migrations;

/// <summary>
/// dotnet ef 設計階段使用的 DbContext factory。
/// 直接建立 DbContextOptions，不經由 Host / DI 解析 scoped 的 DbContext，
/// 避免 dotnet ef 預設 Development 環境啟用 ValidateScopes 時發生
/// "Cannot resolve scoped service from root provider"。
/// </summary>
public class MigrationsContextFactory : IDesignTimeDbContextFactory<SampleContext>
{
	public SampleContext CreateDbContext(string[] args)
	{
		var configuration = new ConfigurationBuilder()
			.SetBasePath(Directory.GetCurrentDirectory())
			.AddJsonFile("appsettings.json", optional: false)
			.AddEnvironmentVariables()
			.AddCommandLine(args)
			.Build();

		var connectionString = configuration.GetConnectionString("MySql")
			?? throw new InvalidOperationException("ConnectionStrings:MySql is not configured.");

		var options = new DbContextOptionsBuilder<SampleContext>()
			.UseMySql(
				connectionString: connectionString,
				serverVersion: ServerVersion.AutoDetect(connectionString),
				mySqlOptionsAction: option => option
					.MigrationsAssembly("GHLearning.CleanArchitectureSample.Migrations"))
			.Options;

		return new SampleContext(options);
	}
}