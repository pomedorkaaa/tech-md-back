using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.Models.SavedSnippet;

namespace tech_md_back.API.Controllers
{
    [Route("api/snippet")]
    [ApiController]
    [Authorize]
    public class SavedSnippetController : ControllerBase
    {
        private readonly ISavedSnippetService _savedSnippetService;

        public SavedSnippetController(ISavedSnippetService savedSnippetService)
        {
            _savedSnippetService = savedSnippetService;
        }

        private int? CurrentUserId =>
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

        private bool IsAdmin => User.IsInRole("Admin");

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUser(int userId)
        {
            if (!IsAdmin && CurrentUserId != userId) return Forbid();
            var snippets = await _savedSnippetService.GetByUserAsync(userId);
            return Ok(snippets);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SavedSnippetCreateData data)
        {
            if (CurrentUserId == null) return Unauthorized();
            // Force userId to current user
            data.UserId = CurrentUserId.Value;

            var created = await _savedSnippetService.CreateAsync(data);
            return Created($"api/snippet/{created.Id}", created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] SavedSnippetUpdateData data)
        {
            var updated = await _savedSnippetService.UpdateAsync(id, data);
            return updated == null ? NotFound() : Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ownerId = await _savedSnippetService.GetOwnerIdAsync(id);
            if (ownerId == null) return NotFound();
            if (!IsAdmin && CurrentUserId != ownerId) return Forbid();
            return await _savedSnippetService.DeleteAsync(id) ? NoContent() : NotFound();
        }
    }
}
