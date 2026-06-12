using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.Domain.Enums;
using tech_md_back.Models.Job;

namespace tech_md_back.API.Controllers
{
    [Route("api/job")]
    [ApiController]
    public class JobController : ControllerBase
    {
        private readonly IJobAction _jobAction;

        public JobController(IJobAction jobAction)
        {
            _jobAction = jobAction;
        }

        [HttpGet("all")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var jobs = await _jobAction.GetAllAsyncAction();
            return Ok(jobs);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int id)
        {
            var job = await _jobAction.GetByIdAsyncAction(id);
            return job == null ? NotFound() : Ok(job);
        }

        [HttpGet("search")]
        [AllowAnonymous]
        public async Task<IActionResult> Search([FromQuery] string q)
        {
            var jobs = await _jobAction.SearchAsyncAction(q);
            return Ok(jobs);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Employer")]
        public async Task<IActionResult> Create([FromBody] JobCreateData data)
        {
            if (!Enum.TryParse<JobType>(data.Type, true, out _))
                return BadRequest(new { Message = $"Invalid Type value. Allowed: {string.Join(", ", Enum.GetNames<JobType>())}" });
            if (data.TestTask?.Type != null && !Enum.TryParse<TestTaskType>(data.TestTask.Type, true, out _))
                return BadRequest(new { Message = $"Invalid TestTaskType value. Allowed: {string.Join(", ", Enum.GetNames<TestTaskType>())}" });
            if (data.TestTask?.Difficulty != null && !Enum.TryParse<Difficulty>(data.TestTask.Difficulty, true, out _))
                return BadRequest(new { Message = $"Invalid TestTaskDifficulty value. Allowed: {string.Join(", ", Enum.GetNames<Difficulty>())}" });

            var created = await _jobAction.CreateAsyncAction(data);
            return Created($"api/job/{created.Id}", created);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Employer")]
        public async Task<IActionResult> Update(int id, [FromBody] JobUpdateData data)
        {
            if (data.Type != null && !Enum.TryParse<JobType>(data.Type, true, out _))
                return BadRequest(new { Message = $"Invalid Type value. Allowed: {string.Join(", ", Enum.GetNames<JobType>())}" });
            if (data.TestTask?.Type != null && !Enum.TryParse<TestTaskType>(data.TestTask.Type, true, out _))
                return BadRequest(new { Message = $"Invalid TestTaskType value. Allowed: {string.Join(", ", Enum.GetNames<TestTaskType>())}" });
            if (data.TestTask?.Difficulty != null && !Enum.TryParse<Difficulty>(data.TestTask.Difficulty, true, out _))
                return BadRequest(new { Message = $"Invalid TestTaskDifficulty value. Allowed: {string.Join(", ", Enum.GetNames<Difficulty>())}" });

            var updated = await _jobAction.UpdateAsyncAction(id, data);
            return updated == null ? NotFound() : Ok(updated);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Employer")]
        public async Task<IActionResult> Delete(int id)
        {
            return await _jobAction.DeleteAsyncAction(id) ? NoContent() : NotFound();
        }
    }
}
