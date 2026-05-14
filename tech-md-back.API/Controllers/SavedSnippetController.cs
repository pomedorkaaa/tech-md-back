using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using tech_md_back.BusinessLogic.Services;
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

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var snippets = await _savedSnippetService.GetAllAsync();
            return Ok(snippets);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var snippet = await _savedSnippetService.GetByIdAsync(id);
            return snippet == null ? NotFound() : Ok(snippet);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUserId(int userId)
        {
            var snippets = await _savedSnippetService.GetByUserIdAsync(userId);
            return Ok(snippets);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SavedSnippetCreateData data)
        {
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
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            return await _savedSnippetService.DeleteAsync(id) ? NoContent() : NotFound();
        }
    }
}
