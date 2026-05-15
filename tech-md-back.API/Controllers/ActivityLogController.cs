using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using tech_md_back.BusinessLogic.Interface;

namespace tech_md_back.API.Controllers
{
    [Route("api/activitylog")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class ActivityLogController : ControllerBase
    {
        private readonly IActivityLogService _activityLogService;

        public ActivityLogController(IActivityLogService activityLogService)
        {
            _activityLogService = activityLogService;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var logs = await _activityLogService.GetAllAsync();
            return Ok(logs);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUser(int userId)
        {
            var logs = await _activityLogService.GetByUserAsync(userId);
            return Ok(logs);
        }
    }
}
