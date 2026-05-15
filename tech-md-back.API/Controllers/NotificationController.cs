using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.Models.Notification;

namespace tech_md_back.API.Controllers
{
    [Route("api/notifications")]
    [ApiController]
    [Authorize]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _notificationService;
        private readonly IMapper _mapper;

        public NotificationController(INotificationService notificationService, IMapper mapper)
        {
            _notificationService = notificationService;
            _mapper = mapper;
        }

        private int? CurrentUserId =>
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

        [HttpGet]
        public async Task<IActionResult> GetMyNotifications()
        {
            if (CurrentUserId == null) return Unauthorized();
            var notifications = await _notificationService.GetUserNotificationsAsync(CurrentUserId.Value);
            return Ok(_mapper.Map<IEnumerable<NotificationResponseData>>(notifications));
        }

        [HttpPost("{id}/read")]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            await _notificationService.MarkAsReadAsync(id);
            return Ok();
        }

        public class BroadcastRequest
        {
            public string Title { get; set; } = string.Empty;
            public string Message { get; set; } = string.Empty;
        }

        [HttpPost("broadcast")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Broadcast([FromBody] BroadcastRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Message))
                return BadRequest(new { Message = "Message is required" });

            var title = string.IsNullOrWhiteSpace(request.Title) ? "Уведомление от администрации" : request.Title;
            await _notificationService.SendBroadcastAsync(title, request.Message);
            return Ok();
        }
    }
}
