using System.Net;

namespace DPM.ApiGateway.Middleware;

public class ExceptionHandlingMiddleware
{
	private readonly RequestDelegate _next;

	public ExceptionHandlingMiddleware(RequestDelegate next)
	{
		_next = next;
	}

	public async Task Invoke(HttpContext context)
	{
		try
		{
			await _next(context);
		}
		catch (UnauthorizedAccessException)
		{
			// Trường hợp:
			// - JWT không hợp lệ
			// - Không resolve được tenant
			// - Truy cập trái phép
			// Gateway convert exception thành HTTP 401
			context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
		}
	}
}
