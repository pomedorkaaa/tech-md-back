using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.Models.Message;

namespace tech_md_back.API.Controllers
{
    [Route("api/message")]
    [ApiController]
    [Authorize]
    public class MessageController : ControllerBase
    {
        private readonly IMessageAction _messageAction;

        public MessageController(IMessageAction messageAction)
        {
            _messageAction = messageAction;
        }

        private int? CurrentUserId =>
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

        [HttpGet("conversation/{conversationId}")]
        public async Task<IActionResult> GetByConversation(int conversationId)
        {
            var messages = await _messageAction.GetByConversationAsyncAction(conversationId);
            return Ok(messages);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MessageCreateData data)
        {
            if (CurrentUserId == null) return Unauthorized();
            // Force senderId to current user
            data.SenderId = CurrentUserId.Value;

            var created = await _messageAction.CreateAsyncAction(data);
            return Created($"api/message/{created.Id}", created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] MessageUpdateData data)
        {
            var updated = await _messageAction.UpdateAsyncAction(id, data);
            return updated == null ? NotFound() : Ok(updated);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            return await _messageAction.DeleteAsyncAction(id) ? NoContent() : NotFound();
        }
    }
}
