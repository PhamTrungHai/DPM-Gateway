using DPM.ApiGateway.Security.Claims;
using DPM.ApiGateway.Tenant.Abstractions;
using DPM.ApiGateway.Tenant.Models;

namespace DPM.ApiGateway.Tenant.Services;

public class JwtTenantResolver : ITenantResolver
{
	private readonly IHttpContextAccessor _httpContextAccessor;

	public JwtTenantResolver(IHttpContextAccessor accessor)
	{
		_httpContextAccessor = accessor;
	}

	public TenantContext Resolve()
	{
		var user = _httpContextAccessor.HttpContext?.User;
		var tenantId = user?.GetTenantId();

		if (string.IsNullOrEmpty(tenantId))
			throw new UnauthorizedAccessException("Tenant not found in JWT");

		return new TenantContext { TenantId = tenantId };
	}
}
