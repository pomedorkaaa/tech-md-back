using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using tech_md_back.BusinessLogic.Interface;

namespace tech_md_back.API.Controllers
{
    [Route("api/admin")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminAction _adminAction;

        public AdminController(IAdminAction adminAction)
        {
            _adminAction = adminAction;
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _adminAction.GetUsersAsyncAction();
            return Ok(users);
        }

        [HttpGet("statistics")]
        public async Task<IActionResult> GetStatistics()
        {
            var stats = await _adminAction.GetStatisticsAsyncAction();
            return Ok(stats);
        }

        [HttpPost("users/{id}/block")]
        public async Task<IActionResult> BlockUser(int id)
        {
            var result = await _adminAction.BlockUserAsyncAction(id);
            return result ? Ok() : NotFound();
        }

        [HttpGet("activity-logs")]
        public async Task<IActionResult> GetActivityLogs()
        {
            var logs = await _adminAction.GetActivityLogsAsyncAction();
            return Ok(logs);
        }
    }
}
