namespace DPM.ApiGateway.Security
{
    public class JwtOptions
    {
        public string Authority { get; init; } = default!;
        public string Audience { get; init; } = default!;
    }
}
