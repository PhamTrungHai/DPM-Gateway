using System.Security.Claims;

namespace DPM.ApiGateway.Security.Claims;

public static class ClaimsExtensions
{
	public static string? GetTenantId(this ClaimsPrincipal user) =>
		user.FindFirst(ClaimConstants.TenantId)?.Value;

	public static string? GetUserId(this ClaimsPrincipal user) =>
		user.FindFirst(ClaimConstants.UserId)?.Value;
}
