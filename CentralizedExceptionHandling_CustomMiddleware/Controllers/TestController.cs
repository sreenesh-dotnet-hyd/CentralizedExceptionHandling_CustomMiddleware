using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CentralizedExceptionHandling_CustomMiddleware.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public IActionResult Test([FromRoute] int a, [FromRoute] int b)
        {
            a = a / b;
            
            return Ok(a);
        }
    }
}
