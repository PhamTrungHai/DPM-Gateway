using DPM.ApiGateway.Routing.Transforms;
using System.Security.Claims;
using Yarp.ReverseProxy.Transforms;
using Yarp.ReverseProxy.Transforms.Builder;

namespace DPM.ApiGateway.Routing
{
	public static class YarpTransformExtensions
	{
		/// <summary>
		/// Add all custom YARP request transforms
		/// </summary>
		public static void AddCustomTransforms(this TransformBuilderContext ctx)
		{
			// temp
			// 1. Remove Authorization (Gateway chịu trách nhiệm auth)
			ctx.AddRequestTransform(context =>
			{
				//context.ProxyRequest.Headers.Remove("Authorization");
				return ValueTask.CompletedTask;
			});

			new UserContextTransform().Apply(ctx);
			new TenantHeaderTransform().Apply(ctx);
			new CorrelationIdTransform().Apply(ctx);
        }
    }
}
