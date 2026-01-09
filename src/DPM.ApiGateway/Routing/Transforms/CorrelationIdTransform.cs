using Yarp.ReverseProxy.Transforms;
using Yarp.ReverseProxy.Transforms.Builder;

namespace DPM.ApiGateway.Routing.Transforms;

public class CorrelationIdTransform
{
	public void Apply(TransformBuilderContext context)
	{
		context.AddRequestTransform(ctx =>
		{
			if (!ctx.HttpContext.Request.Headers.TryGetValue("X-Correlation-Id", out var cid))
				cid = Guid.NewGuid().ToString();

			ctx.ProxyRequest.Headers.Remove("X-Correlation-Id");
			ctx.ProxyRequest.Headers.Add("X-Correlation-Id", cid.ToString());

			return ValueTask.CompletedTask;
		});
	}
}
