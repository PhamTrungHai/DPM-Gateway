namespace DPM.ApiGateway.Extensions;

public static class HttpContextExtensions
{
	public static string? GetSubdomain(this HttpContext context)
	{
		var host = context.Request.Host.Host; // Lấy domain (bỏ port)
											  // Logic: tenant.api.dpm.com -> lấy "tenant"
											  // Giả sử domain gốc là api.dpm.com

		var parts = host.Split('.');
		if (parts.Length >= 3) // Ví dụ: [tenant, api, dpm, com] hoặc [tenant, localhost]
		{
			return parts[0].ToLowerInvariant();
		}
		return null; // Không có subdomain (root domain)
	}
}