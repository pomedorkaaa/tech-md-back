using tech_md_back.DataAccess.Repositories;
using tech_md_back.Domain.Entities;

namespace tech_md_back.BusinessLogic.Services
{
    public interface INotificationService
    {
        Task SendNotificationAsync(int userId, string title, string message);
        Task MarkAsReadAsync(int notificationId);
        Task<IEnumerable<Notification>> GetUserNotificationsAsync(int userId);
    }

    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly IEmailService _emailService;

        public NotificationService(INotificationRepository notificationRepository, IEmailService emailService)
        {
            _notificationRepository = notificationRepository;
            _emailService = emailService;
        }

        public async Task SendNotificationAsync(int userId, string title, string message)
        {
            var notification = new Notification
            {
                UserId = userId,
                Title = title,
                Message = message,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            };

            await _notificationRepository.CreateAsync(notification);
        }

        public async Task MarkAsReadAsync(int notificationId)
        {
            var notification = await _notificationRepository.GetByIdAsync(notificationId);
            if (notification != null)
            {
                notification.IsRead = true;
                await _notificationRepository.UpdateAsync(notification);
            }
        }

        public async Task<IEnumerable<Notification>> GetUserNotificationsAsync(int userId)
        {
            var all = await _notificationRepository.GetAllAsync();
            return all.Where(n => n.UserId == userId).OrderByDescending(n => n.CreatedAt);
        }
    }
}
