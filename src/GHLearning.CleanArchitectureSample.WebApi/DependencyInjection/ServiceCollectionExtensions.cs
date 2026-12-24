using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi;

namespace Microsoft.Extensions.DependencyInjection;

public static class ServiceCollectionExtensions
{
	public static IServiceCollection AddSwaggerGenWithAuth(this IServiceCollection services)
	{
		services.AddSwaggerGen(o =>
		{
			o.CustomSchemaIds(id => id.FullName!.Replace('+', '-'));

			var securityScheme = new OpenApiSecurityScheme
			{
				Name = "JWT Authentication",
				Description = "Enter your JWT token in this field",
				In = ParameterLocation.Header,
				Type = SecuritySchemeType.Http,
				Scheme = JwtBearerDefaults.AuthenticationScheme,
				BearerFormat = "JWT"
			};

			o.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, securityScheme);

			o.AddSecurityRequirement(document => new OpenApiSecurityRequirement
			{
				[new OpenApiSecuritySchemeReference(JwtBearerDefaults.AuthenticationScheme, document)] = []
			});
		});

		return services;
	}
}
