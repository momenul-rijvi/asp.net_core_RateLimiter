using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace RateLimiter.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableRateLimiting("fixed")]
    public class TestsController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetData() => Ok("Data retrieved!");

        [HttpGet("unlimited")]
        [DisableRateLimiting] // Opt-out for specific actions
        public IActionResult GetPublicData() => Ok("Free for all!");
    }
}
