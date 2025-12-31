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
            // 1. Remove Authorization (Gateway chịu trách nhiệm auth)
            ctx.AddRequestTransform(context =>
            {
                //context.ProxyRequest.Headers.Remove("Authorization");
                return ValueTask.CompletedTask;
            });

            // 2. Inject X-User-Id từ JWT (claim sub)
            ctx.AddRequestTransform(context =>
            {
                var userId = context.HttpContext.User?
                    .FindFirst(ClaimTypes.NameIdentifier)
                    ?.Value
                    ?? context.HttpContext.User?
                        .FindFirst("sub")
                        ?.Value;

                if (!string.IsNullOrEmpty(userId))
                {
                    context.ProxyRequest.Headers.Remove("X-User-Id");
                    context.ProxyRequest.Headers.Add("X-User-Id", userId);
                }

                return ValueTask.CompletedTask;
            });



            // 3. Inject X-Tenant
            ctx.AddRequestTransform(context =>
            {
                var tenant =
                    context.HttpContext.Request.Headers["X-Tenant"].ToString();

                if (!string.IsNullOrEmpty(tenant))
                {
                    context.ProxyRequest.Headers.Remove("X-Tenant");
                    context.ProxyRequest.Headers.Add("X-Tenant", tenant);
                }

                return ValueTask.CompletedTask;
            });
        }
    }
}
