using tech_md_back.BusinessLogic.Interface;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Domain.Entities;

namespace tech_md_back.BusinessLogic.Functions.Notification
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly IUserRepository _userRepository;
        private readonly IEmailService _emailService;

        public NotificationService(
            INotificationRepository notificationRepository,
            IUserRepository userRepository,
            IEmailService emailService)
        {
            _notificationRepository = notificationRepository;
            _userRepository = userRepository;
            _emailService = emailService;
        }

        public async System.Threading.Tasks.Task SendNotificationAsync(int userId, string title, string message)
        {
            var notification = new tech_md_back.Domain.Entities.Notification
            {
                UserId = userId,
                Title = title,
                Message = message,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            };

            await _notificationRepository.CreateAsync(notification);
        }

        public async System.Threading.Tasks.Task SendBroadcastAsync(string title, string message)
        {
            var users = await _userRepository.GetAllAsync();
            var now = DateTime.UtcNow;
            foreach (var user in users)
            {
                var notification = new tech_md_back.Domain.Entities.Notification
                {
                    UserId = user.Id,
                    Title = title,
                    Message = message,
                    IsRead = false,
                    CreatedAt = now
                };
                await _notificationRepository.CreateAsync(notification);
            }
        }

        public async System.Threading.Tasks.Task MarkAsReadAsync(int notificationId)
        {
            var notification = await _notificationRepository.GetByIdAsync(notificationId);
            if (notification != null)
            {
                notification.IsRead = true;
                await _notificationRepository.UpdateAsync(notification);
            }
        }

        public async System.Threading.Tasks.Task<IEnumerable<tech_md_back.Domain.Entities.Notification>> GetUserNotificationsAsync(int userId)
        {
            var all = await _notificationRepository.GetAllAsync();
            return all.Where(n => n.UserId == userId).OrderByDescending(n => n.CreatedAt);
        }
    }
}
