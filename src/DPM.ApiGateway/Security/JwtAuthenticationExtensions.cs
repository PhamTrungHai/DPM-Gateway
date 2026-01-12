using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace DPM.ApiGateway.Security;

public static class JwtAuthenticationExtensions
{
	public static IServiceCollection AddJwtAuth(
		this IServiceCollection services,
		IConfiguration config)
	{
		var jwt = config.GetSection("Jwt").Get<JwtOptions>()!;

		services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
			.AddJwtBearer(options =>
			{
				options.Authority = jwt.Authority;
				options.Audience = jwt.Audience;
				options.RequireHttpsMetadata = true;
			});

		return services;
	}
}
