using DPM.ApiGateway.Configuration;
using DPM.ApiGateway.Extensions;
using Microsoft.Extensions.Options;

namespace DPM.ApiGateway.Routing.Routing;

public interface ITenantRoutingService
{
	string ResolveCluster(string? tenantId);
}

public class TenantRoutingService : ITenantRoutingService
{
	private readonly TenantRoutingOptions _options;
	private readonly IHttpContextAccessor _httpContextAccessor;

	public TenantRoutingService(IOptions<TenantRoutingOptions> options, IHttpContextAccessor accessor)
	{
		_options = options.Value;
		_httpContextAccessor = accessor;
	}

	public string ResolveCluster(string? tenantId)
	{
		var context = _httpContextAccessor.HttpContext;
		var path = context?.Request.Path.Value?.ToLowerInvariant() ?? string.Empty;

		// --- 1. ƯU TIÊN ĐỊNH TUYẾN THEO LOẠI SERVICE ---

		// Nếu gọi Identity/Auth: Luôn về cụm Identity (bất kể tenant nào)
		if (path.StartsWith("/api/auth", StringComparison.OrdinalIgnoreCase))
		{
			return "cluster-identity"; // Phải khớp tên trong yarp.json
		}

		// --- 2. XỬ LÝ TENANT CHO CÁC SERVICE NGHIỆP VỤ (Workflow, Task, v.v) ---

		// Nếu tenantId chưa có (chưa login), fallback sang lấy Subdomain
		if (string.IsNullOrEmpty(tenantId))
		{
			tenantId = context?.GetSubdomain();
		}

		// Nếu vẫn không tìm thấy tenant (VD: gọi IP trực tiếp), trả về Default
		if (string.IsNullOrWhiteSpace(tenantId))
		{
			return _options.DefaultCluster;
		}

		// --- 3. KIỂM TRA MAPPING (VIP/DEDICATED) ---

		// Kiểm tra xem Tenant này có được cấu hình sang cụm server riêng không
		if (_options.Mappings.TryGetValue(tenantId.ToLowerInvariant(), out var dedicatedCluster))
		{
			return dedicatedCluster;
		}

		// Nếu không có cấu hình riêng -> Về cụm mặc định (Shared/Workflow)
		return _options.DefaultCluster;
	}
}