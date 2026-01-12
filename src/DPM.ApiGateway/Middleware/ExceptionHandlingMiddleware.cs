using System.Net;
using System.Security;
using ILogger = Serilog.ILogger;

namespace DPM.ApiGateway.Middleware;

public class ExceptionHandlingMiddleware
{
	private readonly RequestDelegate _next;
	private ILogger _logger;

	public ExceptionHandlingMiddleware(RequestDelegate next, ILogger logger)
	{
		_next = next;
		_logger = logger;
	}

	public async Task Invoke(HttpContext context)
	{
		try
		{
			await _next(context);
		}
		catch (Exception ex)
		{
			 _logger.Error(ex, "An error occurred");

			switch (ex)
			{
				case UnauthorizedAccessException: // Lỗi Token/Auth
					context.Response.StatusCode = (int)HttpStatusCode.Unauthorized; // 401
					break;
				case SecurityException: // Lỗi Tenant không được phép/không tồn tại
					context.Response.StatusCode = (int)HttpStatusCode.Forbidden; // 403
					break;
				default:
					context.Response.StatusCode = (int)HttpStatusCode.InternalServerError; // 500
					break;
			}
		}
	}
}
