using DPM.ApiGateway.Routing;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
var environment = builder.Environment.EnvironmentName;
var yarpFile = environment switch
{
    "Development" => ".Development",
    "Staging" => ".Staging",
    "Production" => ".Production",
    _ => string.Empty
};
builder.Configuration.AddJsonFile($"yarp{yarpFile}.json", optional: false, reloadOnChange: true);
builder.Services
   .AddReverseProxy()
   .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"))
   .AddTransforms(context =>
   {
       context.AddCustomTransforms();
   });


var app = builder.Build();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();


//app.UseMiddleware<CorrelationIdMiddleware>();
//app.UseMiddleware<TenantResolutionMiddleware>();
//app.UseMiddleware<UserContextMiddleware>();
app.MapReverseProxy();
app.Run();