namespace DPM.ApiGateway.Configuration;

public class TenantRoutingOptions
{
	public string DefaultCluster { get; init; } = default!;
	public Dictionary<string, string> Mappings { get; init; } = new();
}

