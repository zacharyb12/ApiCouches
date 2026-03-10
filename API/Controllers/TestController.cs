using API.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController(ITestService _service) : ControllerBase
    {
        // API : Application Programming Interface
        // Le controlleur sert uniquement à verifier ce qui rentre et ce qui sort de l'api 

        [HttpGet]
        public ActionResult GetInfos()
        {
            var result = _service.GetInfos();

            return Ok(result);
        }
    }
}
