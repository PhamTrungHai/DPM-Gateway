using DPM.ApiGateway.Extensions;
using DPM.ApiGateway.Security.Claims;
using Yarp.ReverseProxy.Transforms;
using Yarp.ReverseProxy.Transforms.Builder;

namespace DPM.ApiGateway.Routing.Transforms;

public class TenantHeaderTransform
{
	public void Apply(TransformBuilderContext context)
	{
		context.AddRequestTransform(ctx =>
		{
			// Ưu tiên lấy từ JWT trước (đã validate ở middleware trên)
			var tenantId = ctx.HttpContext.User.GetTenantId();

			// Nếu không có JWT (endpoint public), lấy từ Subdomain
			if (string.IsNullOrEmpty(tenantId))
			{
				tenantId = ctx.HttpContext.GetSubdomain();
			}

			if (!string.IsNullOrEmpty(tenantId))
			{
				ctx.ProxyRequest.Headers.Remove("X-Tenant");
				ctx.ProxyRequest.Headers.Add("X-Tenant", tenantId);
			}

			return ValueTask.CompletedTask;
		});
	}
}