using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.Models.Conversation;

namespace tech_md_back.API.Controllers
{
    [Route("api/conversation")]
    [ApiController]
    [Authorize]
    public class ConversationController : ControllerBase
    {
        private readonly IConversationAction _conversationAction;

        public ConversationController(IConversationAction conversationAction)
        {
            _conversationAction = conversationAction;
        }

        private int? CurrentUserId =>
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

        private bool IsAdminOrEmployer => User.IsInRole("Admin") || User.IsInRole("Employer");

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUser(int userId)
        {
            if (!IsAdminOrEmployer && CurrentUserId != userId) return Forbid();
            var conversations = await _conversationAction.GetByUserAsyncAction(userId);
            return Ok(conversations);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var conversation = await _conversationAction.GetByIdAsyncAction(id);
            if (conversation == null) return NotFound();
            if (!IsAdminOrEmployer && CurrentUserId != conversation.UserId) return Forbid();
            return Ok(conversation);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ConversationCreateData data)
        {
            if (CurrentUserId == null) return Unauthorized();
            data.UserId = CurrentUserId.Value;
            var created = await _conversationAction.CreateAsyncAction(data);
            return Created($"api/conversation/{created.Id}", created);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            return await _conversationAction.DeleteAsyncAction(id) ? NoContent() : NotFound();
        }
    }
}
