using Microsoft.AspNetCore.Mvc;

namespace tech_md_back.API.Controllers
{
  [Route("api/[controller]")]
  [ApiController]
  public class HealthController : ControllerBase
  {
    [HttpGet("macan")]
    public IActionResult Macan()
    {
      return Ok("huesos");
    }
  }
}
