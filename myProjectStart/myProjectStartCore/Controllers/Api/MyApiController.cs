using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using myProjectStartCore.AppsCore;

namespace myProjectStartCore.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    [CodeAuthorize(Role.USER)]
    public class MyApiController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new { message = "API endpoint" });
        }
    }
}
