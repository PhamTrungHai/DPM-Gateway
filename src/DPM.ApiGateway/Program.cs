using DPM.ApiGateway.Configuration;
using DPM.ApiGateway.Logging;
using DPM.ApiGateway.Middleware;
using DPM.ApiGateway.Routing;
using DPM.ApiGateway.Security;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// 1. SETUP LOGGING (Serilog)
builder.Host.UseSerilog(Serilogger.Configure);

// 2. LOAD CONFIGURATION (YARP & AppSettings)
builder.Configuration.AddYarpConfiguration(builder.Environment);

// 3. REGISTER SERVICES
builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor();
builder.Services.AddHealthChecks();

// Authentication & Custom Services
builder.Services.AddJwtAuth(builder.Configuration);
builder.Services.AddGatewayServices(builder.Configuration);

// YARP Core
builder.Services.AddReverseProxy()
	.LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"))
	.AddTransforms(ctx => ctx.AddCustomTransforms());

// ==================================================================

var app = builder.Build();

// 4. MIDDLEWARE PIPELINE

// A. Global Error Handling (Luôn ở đầu để bắt mọi lỗi bên dưới)
app.UseMiddleware<ExceptionHandlingMiddleware>();

// B. Infrastructure Middleware
app.UseHttpsRedirection();
app.UseMiddleware<CorrelationIdMiddleware>(); // Gán ID sớm để log phía sau có ID
app.UseSerilogRequestLogging(); // Ghi log HTTP request (của Serilog)

// C. Security Pipeline
app.UseAuthentication();
app.UseMiddleware<TenantConsistencyMiddleware>(); // Đọc thông tin User để so sánh với Subdomain
app.UseAuthorization();

// D. Endpoints
app.MapControllers();
app.MapReverseProxy();

app.MapHealthChecks("/health");

app.Run();