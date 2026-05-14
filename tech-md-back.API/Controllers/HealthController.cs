using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace tech_md_back.API.Controllers
{
  [Route("api/[controller]")]
  [ApiController]
  public class HealthController : ControllerBase
  {
    [HttpGet("macan")]
    [AllowAnonymous]
    public IActionResult Macan()
    {
      return Ok("huesos");
    }
  }
}
