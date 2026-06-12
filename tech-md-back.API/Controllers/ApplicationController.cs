using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;
using System.Threading.Tasks;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.Domain.Enums;
using tech_md_back.Models.Application;

namespace tech_md_back.API.Controllers
{
    [Route("api/application")]
    [ApiController]
    [Authorize]
    public class ApplicationController : ControllerBase
    {
        private readonly IApplicationAction _applicationAction;

        public ApplicationController(IApplicationAction applicationAction)
        {
            _applicationAction = applicationAction;
        }

        private int? CurrentUserId =>
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

        private bool IsAdminOrEmployer => User.IsInRole("Admin") || User.IsInRole("Employer");

        [HttpGet("all")]
        [Authorize(Roles = "Admin,Employer")]
        public async Task<IActionResult> GetAll()
        {
            var applications = await _applicationAction.GetAllAsyncAction();
            return Ok(applications);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var application = await _applicationAction.GetByIdAsyncAction(id);
            if (application == null) return NotFound();
            return Ok(application);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUserId(int userId)
        {
            // Candidate may only fetch their own applications
            if (!IsAdminOrEmployer && CurrentUserId != userId)
                return Forbid();

            var applications = await _applicationAction.GetByUserAsyncAction(userId);
            return Ok(applications);
        }

        [HttpPost]
        [Authorize(Roles = "Candidate")]
        public async Task<IActionResult> Create([FromBody] ApplicationCreateData data)
        {
            if (CurrentUserId == null) return Unauthorized();
            // Force userId to current user — never trust the body
            data.UserId = CurrentUserId.Value;

            var created = await _applicationAction.CreateAsyncAction(data);
            return Created($"api/application/{created.Id}", created);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Employer")]
        public async Task<IActionResult> Update(int id, [FromBody] ApplicationUpdateData data)
        {
            if (data.Status != null && !Enum.TryParse<ApplicationStatus>(data.Status, true, out _))
                return BadRequest(new { Message = $"Invalid Status value. Allowed: {string.Join(", ", Enum.GetNames<ApplicationStatus>())}" });

            var updated = await _applicationAction.UpdateStatusAsyncAction(id, data);
            return updated == null ? NotFound() : Ok(updated);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            return await _applicationAction.DeleteAsyncAction(id) ? NoContent() : NotFound();
        }
    }
}
