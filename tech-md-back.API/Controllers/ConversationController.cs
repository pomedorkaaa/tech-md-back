using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using tech_md_back.BusinessLogic.Services;
using tech_md_back.Models.Conversation;

namespace tech_md_back.API.Controllers
{
    [Route("api/conversation")]
    [ApiController]
    [Authorize]
    public class ConversationController : ControllerBase
    {
        private readonly IConversationService _conversationService;

        public ConversationController(IConversationService conversationService)
        {
            _conversationService = conversationService;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var conversations = await _conversationService.GetAllAsync();
            return Ok(conversations);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var conversation = await _conversationService.GetByIdAsync(id);
            return conversation == null ? NotFound() : Ok(conversation);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ConversationCreateData data)
        {
            var created = await _conversationService.CreateAsync(data);
            return Created($"api/conversation/{created.Id}", created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ConversationUpdateData data)
        {
            var updated = await _conversationService.UpdateAsync(id, data);
            return updated == null ? NotFound() : Ok(updated);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            return await _conversationService.DeleteAsync(id) ? NoContent() : NotFound();
        }
    }
}
