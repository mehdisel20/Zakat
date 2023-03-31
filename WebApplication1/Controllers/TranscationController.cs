using Microsoft.AspNetCore.Mvc;

namespace Coopzakat.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class TranscationController : ControllerBase
    {
        [HttpGet]
       
       
        public string Get()
        {
            return "Hello, World!";
        }
    }
}
