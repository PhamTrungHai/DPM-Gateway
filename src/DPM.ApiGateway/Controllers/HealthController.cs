using Microsoft.AspNetCore.Mvc;
namespace DPM.ApiGateway.Controllers
{
    [ApiController]
    [Route("health")]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get() => Ok("Gateway OK");
    }
}
