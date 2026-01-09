using System.Diagnostics;

namespace DPM.ApiGateway.Middleware;

public class ObservabilityMiddleware
{
	private readonly RequestDelegate _next;
	private readonly ILogger<ObservabilityMiddleware> _logger;

	public ObservabilityMiddleware(RequestDelegate next, ILogger<ObservabilityMiddleware> logger)
	{
		_next = next;
		_logger = logger;
	}

	public async Task Invoke(HttpContext context)
	{
		var sw = Stopwatch.StartNew();

		var correlationId = context.Request.Headers["X-Correlation-Id"].FirstOrDefault();
		var tenant = context.User.FindFirst("tenant_id")?.Value;
		var userId = context.User.FindFirst("sub")?.Value;

		using (_logger.BeginScope(new Dictionary<string, object?>
		{
			["CorrelationId"] = correlationId,
			["Tenant"] = tenant,
			["UserId"] = userId,
			["Method"] = context.Request.Method,
			["Path"] = context.Request.Path
		}))
		{
			try
			{
				_logger.LogInformation("Request started");

				await _next(context);

				sw.Stop();

				_logger.LogInformation(
					"Request finished with status {StatusCode} in {ElapsedMs} ms",
					context.Response.StatusCode,
					sw.ElapsedMilliseconds);
			}
			catch (Exception ex)
			{
				sw.Stop();

				_logger.LogError(
					ex,
					"Request failed after {ElapsedMs} ms",
					sw.ElapsedMilliseconds);

				throw;
			}
		}
	}
}
