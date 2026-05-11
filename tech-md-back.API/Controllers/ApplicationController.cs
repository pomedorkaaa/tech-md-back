using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using tech_md_back.BusinessLogic.Services;
using tech_md_back.Domain.Enums;
using tech_md_back.Models.Application;

namespace tech_md_back.API.Controllers
{
    [Route("api/application")]
    [ApiController]
    [Authorize]
    public class ApplicationController : ControllerBase
    {
        private readonly IApplicationService _applicationService;

        public ApplicationController(IApplicationService applicationService)
        {
            _applicationService = applicationService;
        }

        [HttpGet("all")]
        [Authorize(Roles = "Admin,Employer")]
        public async Task<IActionResult> GetAll()
        {
            var applications = await _applicationService.GetAllAsync();
            return Ok(applications);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var application = await _applicationService.GetByIdAsync(id);
            return application == null ? NotFound() : Ok(application);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUserId(int userId)
        {
            var applications = await _applicationService.GetByUserIdAsync(userId);
            return Ok(applications);
        }

        [HttpGet("job/{jobId}")]
        [Authorize(Roles = "Admin,Employer")]
        public async Task<IActionResult> GetByJobId(int jobId)
        {
            var applications = await _applicationService.GetByJobIdAsync(jobId);
            return Ok(applications);
        }

        [HttpPost]
        [Authorize(Roles = "Candidate")]
        public async Task<IActionResult> Create([FromBody] ApplicationCreateData data)
        {
            var created = await _applicationService.CreateAsync(data);
            return Created($"api/application/{created.Id}", created);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Employer")]
        public async Task<IActionResult> Update(int id, [FromBody] ApplicationUpdateData data)
        {
            if (data.Status != null && !Enum.TryParse<ApplicationStatus>(data.Status, true, out _))
                return BadRequest(new { Message = $"Invalid Status value. Allowed: {string.Join(", ", Enum.GetNames<ApplicationStatus>())}" });

            var updated = await _applicationService.UpdateAsync(id, data);
            return updated == null ? NotFound() : Ok(updated);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            return await _applicationService.DeleteAsync(id) ? NoContent() : NotFound();
        }
    }
}
