using Microsoft.AspNetCore.Mvc;
namespace DPM.ApiGateway.Controllers
{
    [ApiController]
    [Route("/{tenant}/[controller]")]
    public class BaseController : ControllerBase
	{

    }
}
