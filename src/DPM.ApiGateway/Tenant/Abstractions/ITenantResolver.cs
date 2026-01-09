using DPM.ApiGateway.Tenant.Models;

namespace DPM.ApiGateway.Tenant.Abstractions;

public interface ITenantResolver
{
	TenantContext Resolve();
}
