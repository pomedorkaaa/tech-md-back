using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.Models.SavedSnippet;

namespace tech_md_back.API.Controllers
{
    [Route("api/snippet")]
    [ApiController]
    [Authorize]
    public class SavedSnippetController : ControllerBase
    {
        private readonly ISavedSnippetAction _savedSnippetAction;

        public SavedSnippetController(ISavedSnippetAction savedSnippetAction)
        {
            _savedSnippetAction = savedSnippetAction;
        }

        private int? CurrentUserId =>
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

        private bool IsAdmin => User.IsInRole("Admin");

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUser(int userId)
        {
            if (!IsAdmin && CurrentUserId != userId) return Forbid();
            var snippets = await _savedSnippetAction.GetByUserAsyncAction(userId);
            return Ok(snippets);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SavedSnippetCreateData data)
        {
            if (CurrentUserId == null) return Unauthorized();
            // Force userId to current user
            data.UserId = CurrentUserId.Value;

            var created = await _savedSnippetAction.CreateAsyncAction(data);
            return Created($"api/snippet/{created.Id}", created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] SavedSnippetUpdateData data)
        {
            var updated = await _savedSnippetAction.UpdateAsyncAction(id, data);
            return updated == null ? NotFound() : Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ownerId = await _savedSnippetAction.GetOwnerIdAsyncAction(id);
            if (ownerId == null) return NotFound();
            if (!IsAdmin && CurrentUserId != ownerId) return Forbid();
            return await _savedSnippetAction.DeleteAsyncAction(id) ? NoContent() : NotFound();
        }
    }
}
