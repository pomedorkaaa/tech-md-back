using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.Domain.Enums;
using tech_md_back.Models.Task;

namespace tech_md_back.API.Controllers
{
    [Route("api/task")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TaskController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpGet("all")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var tasks = await _taskService.GetAllAsync();
            return Ok(tasks);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int id)
        {
            var task = await _taskService.GetByIdAsync(id);
            return task == null ? NotFound() : Ok(task);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Employer")]
        public async Task<IActionResult> Create([FromBody] TaskCreateData data)
        {
            if (!Enum.TryParse<Difficulty>(data.Difficulty, true, out _))
                return BadRequest(new { Message = $"Invalid Difficulty value. Allowed: {string.Join(", ", Enum.GetNames<Difficulty>())}" });

            var created = await _taskService.CreateAsync(data);
            return Created($"api/task/{created.Id}", created);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Employer")]
        public async Task<IActionResult> Update(int id, [FromBody] TaskUpdateData data)
        {
            if (data.Difficulty != null && !Enum.TryParse<Difficulty>(data.Difficulty, true, out _))
                return BadRequest(new { Message = $"Invalid Difficulty value. Allowed: {string.Join(", ", Enum.GetNames<Difficulty>())}" });

            var updated = await _taskService.UpdateAsync(id, data);
            return updated == null ? NotFound() : Ok(updated);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Employer")]
        public async Task<IActionResult> Delete(int id)
        {
            return await _taskService.DeleteAsync(id) ? NoContent() : NotFound();
        }
    }
}
