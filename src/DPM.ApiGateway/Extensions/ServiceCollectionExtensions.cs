using DPM.ApiGateway.Configuration;
using DPM.ApiGateway.Routing.Routing;

public static class ServiceCollectionExtensions
{
	public static IServiceCollection AddGatewayServices(
		this IServiceCollection services,
		IConfiguration configuration)
	{
		services.Configure<TenantRoutingOptions>(
			configuration.GetSection("TenantRouting"));

		services.AddSingleton<ITenantRoutingService, TenantRoutingService>();

		return services;
	}
}
