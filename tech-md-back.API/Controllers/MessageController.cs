using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using tech_md_back.BusinessLogic.Interface;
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

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MessageCreateData data)
        {
            var created = await _messageService.CreateAsync(data);
            return Created($"api/message/{created.Id}", created);
        }
    }
}
