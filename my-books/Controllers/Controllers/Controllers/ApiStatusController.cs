using Microsoft.AspNetCore.Mvc;

namespace my_books.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApiStatusController : ControllerBase
    {
        [HttpGet("health")]
        public IActionResult GetHealth()
        {
            return Ok(new
            {
                status = "Healthy",
                timestampUtc = DateTime.UtcNow
            });
        }
    }
}
