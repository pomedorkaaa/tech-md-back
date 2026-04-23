using Microsoft.AspNetCore.Mvc;
using tech_md_back.BusinessLogic.Services;
using tech_md_back.Models.ActivityLog;

namespace tech_md_back.API.Controllers
{
    [Route("api/activitylog")]
    [ApiController]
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

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var log = await _activityLogService.GetByIdAsync(id);
            return log == null ? NotFound() : Ok(log);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ActivityLogCreateRequest request)
        {
            var created = await _activityLogService.CreateAsync(request.Action, request.User, request.Type);
            return Created($"api/activitylog/{created.Id}", created);
        }
    }

    public class ActivityLogCreateRequest
    {
        public string Action { get; set; } = string.Empty;
        public string User { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
    }
}
