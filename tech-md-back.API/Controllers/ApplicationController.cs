using Microsoft.AspNetCore.Mvc;
using tech_md_back.BusinessLogic.Services;
using tech_md_back.Domain.Enums;
using tech_md_back.Models.Application;

namespace tech_md_back.API.Controllers
{
    [Route("api/application")]
    [ApiController]
    public class ApplicationController : ControllerBase
    {
        private readonly IApplicationService _applicationService;

        public ApplicationController(IApplicationService applicationService)
        {
            _applicationService = applicationService;
        }

        [HttpGet("all")]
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
        public async Task<IActionResult> GetByJobId(int jobId)
        {
            var applications = await _applicationService.GetByJobIdAsync(jobId);
            return Ok(applications);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ApplicationCreateData data)
        {
            var created = await _applicationService.CreateAsync(data);
            return Created($"api/application/{created.Id}", created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ApplicationUpdateData data)
        {
            if (data.Status != null && !Enum.TryParse<ApplicationStatus>(data.Status, true, out _))
                return BadRequest(new { Message = $"Invalid Status value. Allowed: {string.Join(", ", Enum.GetNames<ApplicationStatus>())}" });

            var updated = await _applicationService.UpdateAsync(id, data);
            return updated == null ? NotFound() : Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            return await _applicationService.DeleteAsync(id) ? NoContent() : NotFound();
        }
    }
}
