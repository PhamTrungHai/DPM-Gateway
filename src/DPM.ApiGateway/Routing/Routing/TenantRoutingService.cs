using DPM.ApiGateway.Configuration;
using Microsoft.Extensions.Options;
using System.Security;


namespace DPM.ApiGateway.Routing.Routing;

public interface ITenantRoutingService
{
	string ResolveCluster(string tenantId);
}

public class TenantRoutingService : ITenantRoutingService
{
	private readonly TenantRoutingOptions _options;

	public TenantRoutingService(IOptions<TenantRoutingOptions> options)
	{
		_options = options.Value;
	}

	public string ResolveCluster(string tenantId)
	{
		if (string.IsNullOrWhiteSpace(tenantId))
			throw new UnauthorizedAccessException("Tenant is required");

		tenantId = tenantId.ToLowerInvariant();

		if (_options.Mappings.TryGetValue(tenantId, out var cluster))
			return cluster;

		throw new SecurityException($"Unknown tenant: {tenantId}");
	}
}
