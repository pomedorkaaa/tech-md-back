using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.Domain.Enums;
using tech_md_back.Models.ActivityLog;

namespace tech_md_back.API.Controllers
{
    [Route("api/activitylog")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class ActivityLogController : ControllerBase
    {
        private readonly IActivityLogAction _activityLogAction;

        public ActivityLogController(IActivityLogAction activityLogAction)
        {
            _activityLogAction = activityLogAction;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var logs = await _activityLogAction.GetAllAsyncAction();
            return Ok(logs);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUser(int userId)
        {
            var logs = await _activityLogAction.GetByUserAsyncAction(userId);
            return Ok(logs);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ActivityLogCreateRequest request)
        {
            if (!Enum.TryParse<ActivityType>(request.Type, true, out _))
                return BadRequest(new { Message = $"Invalid Type value. Allowed: {string.Join(", ", Enum.GetNames<ActivityType>())}" });

            var created = await _activityLogAction.CreateAsyncAction(request.Action, request.UserId, request.Type);
            return Created($"api/activitylog/{created.Id}", created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ActivityLogUpdateData data)
        {
            if (data.Type != null && !Enum.TryParse<ActivityType>(data.Type, true, out _))
                return BadRequest(new { Message = $"Invalid Type value. Allowed: {string.Join(", ", Enum.GetNames<ActivityType>())}" });

            var updated = await _activityLogAction.UpdateAsyncAction(id, data);
            return updated == null ? NotFound() : Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            return await _activityLogAction.DeleteAsyncAction(id) ? NoContent() : NotFound();
        }
    }

    public class ActivityLogCreateRequest
    {
        [Required]
        public string Action { get; set; } = string.Empty;
        [Required]
        [Range(1, int.MaxValue)]
        public int UserId { get; set; }
        [Required]
        [RegularExpression(@"^(Create|Update|Delete|Login|System)$")]
        public string Type { get; set; } = string.Empty;
    }
}
