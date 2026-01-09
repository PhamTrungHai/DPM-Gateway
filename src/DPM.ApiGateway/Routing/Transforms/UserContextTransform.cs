using DPM.ApiGateway.Security.Claims;
using Yarp.ReverseProxy.Transforms;
using Yarp.ReverseProxy.Transforms.Builder;

namespace DPM.ApiGateway.Routing.Transforms;

public class UserContextTransform
{
	public void Apply(TransformBuilderContext context)
	{
		// 2. Inject X-User-Id từ JWT (claim sub)
		context.AddRequestTransform(ctx =>
		{
			var userId = ctx.HttpContext.User.GetUserId();
			if (!string.IsNullOrEmpty(userId))
			{
				ctx.ProxyRequest.Headers.Remove("X-User-Id");
				ctx.ProxyRequest.Headers.Add("X-User-Id", userId);
			}
			return ValueTask.CompletedTask;
		});
	}
}
