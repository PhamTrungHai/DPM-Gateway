using DPM.ApiGateway.Middleware;
using DPM.ApiGateway.Routing;
using DPM.ApiGateway.Security;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// === SERILOG ===
builder.Host.UseSerilog((context, services, loggerConfig) =>
{
	loggerConfig
		.ReadFrom.Configuration(context.Configuration)
		.ReadFrom.Services(services)
		.Enrich.FromLogContext();
});

builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor();

// Authentication
builder.Services.AddJwtAuth(builder.Configuration);

// YARP
builder.Services.AddReverseProxy()
	.LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"))
	.AddTransforms(ctx => ctx.AddCustomTransforms());

// Custom services
builder.Services.AddGatewayServices(builder.Configuration);

var app = builder.Build();

app.UseHttpsRedirection();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<ObservabilityMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapReverseProxy();

app.MapGet("/health", () => Results.Ok(new
{
	status = "OK",
	service = "DPM.Gateway",
	timestamp = DateTime.UtcNow
}));

app.Run();