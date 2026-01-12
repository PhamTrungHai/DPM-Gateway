
using DPM.ApiGateway.Extensions;
using DPM.ApiGateway.Security.Claims;

namespace DPM.ApiGateway.Middleware;

public class TenantConsistencyMiddleware
{
	private readonly RequestDelegate _next;

	public TenantConsistencyMiddleware(RequestDelegate next)
	{
		_next = next;
	}

	public async Task Invoke(HttpContext context)
	{
		// 1. Lấy Tenant từ Subdomain
		var subdomainTenant = context.GetSubdomain();

		// 2. Lấy Tenant từ JWT (nếu user đã đăng nhập) 
		if (context.User.Identity?.IsAuthenticated == true)
		{
			var jwtTenant = context.User.GetTenantId();

			// 3. SO SÁNH: Nếu đang ở subdomain 'abc' mà token là của tenant 'xyz' -> CHẶN
			if (!string.IsNullOrEmpty(subdomainTenant) &&
				!string.Equals(subdomainTenant, jwtTenant, StringComparison.OrdinalIgnoreCase))
			{
				context.Response.StatusCode = StatusCodes.Status403Forbidden;
				await context.Response.WriteAsync("Tenant mismatch: Subdomain does not match Token.");
				return;
			}
		}

		await _next(context);
	}
}