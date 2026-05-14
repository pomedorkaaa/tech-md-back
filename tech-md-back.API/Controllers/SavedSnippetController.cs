using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUser(int userId)
        {
            var snippets = await _savedSnippetService.GetByUserAsync(userId);
            return Ok(snippets);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SavedSnippetCreateData data)
        {
            var created = await _savedSnippetService.CreateAsync(data);
            return Created($"api/snippet/{created.Id}", created);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            return await _savedSnippetService.DeleteAsync(id) ? NoContent() : NotFound();
        }
    }
}
