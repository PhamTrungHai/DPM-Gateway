using DPM.ApiGateway.Security.Claims;
using Yarp.ReverseProxy.Transforms;
using Yarp.ReverseProxy.Transforms.Builder;

namespace DPM.ApiGateway.Routing.Transforms;

public class TenantHeaderTransform
{
	public void Apply(TransformBuilderContext context)
	{
		// 3. Inject X-Tenant
		context.AddRequestTransform(ctx =>
		{
			var tenantId = ctx.HttpContext.User.GetTenantId();
			ctx.ProxyRequest.Headers.Remove("X-Tenant");
			ctx.ProxyRequest.Headers.Add("X-Tenant", tenantId!);
			return ValueTask.CompletedTask;
		});
	}
}
