namespace DPM.ApiGateway.Middleware;

/// <summary>
/// Middleware chịu trách nhiệm đảm bảo mọi HTTP request
/// đi qua API Gateway đều có Correlation Id.
/// 
/// Correlation Id dùng để:
/// - Trace request xuyên suốt Gateway → Backend services
/// - Gom log, debug production
/// - Phục vụ observability (logging, tracing, monitoring)
/// </summary>
public class CorrelationIdMiddleware
{
	private readonly RequestDelegate _next;

	public CorrelationIdMiddleware(RequestDelegate next)
	{
		_next = next;
	}

	/// <summary>
	/// Method được gọi cho mỗi request
	/// </summary>
	public async Task Invoke(HttpContext context)
	{
		// Kiểm tra xem client đã gửi Correlation Id hay chưa
		if (!context.Request.Headers.ContainsKey("X-Correlation-Id"))
		{
			// Nếu chưa có:
			// - Gateway sinh ra Correlation Id mới
			// - Đảm bảo request nào cũng có ID để trace
			context.Request.Headers["X-Correlation-Id"] = Guid.NewGuid().ToString();
		}

		await _next(context);
	}
}
