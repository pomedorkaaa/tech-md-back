using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using tech_md_back.BusinessLogic.Services;
using tech_md_back.Models.Message;

namespace tech_md_back.API.Controllers
{
    [Route("api/message")]
    [ApiController]
    [Authorize]
    public class MessageController : ControllerBase
    {
        private readonly IMessageService _messageService;

        public MessageController(IMessageService messageService)
        {
            _messageService = messageService;
        }

        [HttpGet("conversation/{conversationId}")]
        public async Task<IActionResult> GetByConversation(int conversationId)
        {
            var messages = await _messageService.GetByConversationAsync(conversationId);
            return Ok(messages);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var message = await _messageService.GetByIdAsync(id);
            return message == null ? NotFound() : Ok(message);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MessageCreateData data)
        {
            var created = await _messageService.CreateAsync(data);
            return Created($"api/message/{created.Id}", created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] MessageUpdateData data)
        {
            var updated = await _messageService.UpdateAsync(id, data);
            return updated == null ? NotFound() : Ok(updated);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            return await _messageService.DeleteAsync(id) ? NoContent() : NotFound();
        }
    }
}
