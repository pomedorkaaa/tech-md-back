using System.Collections.Generic;
using System.Threading.Tasks;
using tech_md_back.BusinessLogic.Core.Notification;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Domain.Entities;

namespace tech_md_back.BusinessLogic.Functions.Notification
{
    public class NotificationFlow : NotificationActions, INotificationAction
    {
        public NotificationFlow(
            INotificationRepository notificationRepository,
            IUserRepository userRepository,
            IEmailService emailService) // Использует IEmailService (внедренная зависимость, мы обновим внедрение DI)
            : base(notificationRepository, userRepository, emailService)
        {
        }

        public async Task SendNotificationAsyncAction(int userId, string title, string message)
        {
            await ExecuteSendNotificationAsyncAction(userId, title, message);
        }

        public async Task SendBroadcastAsyncAction(string title, string message)
        {
            await ExecuteSendBroadcastAsyncAction(title, message);
        }

        public async Task MarkAsReadAsyncAction(int notificationId)
        {
            await ExecuteMarkAsReadAsyncAction(notificationId);
        }

        public async Task<IEnumerable<Domain.Entities.Notification>> GetUserNotificationsAsyncAction(int userId)
        {
            return await ExecuteGetUserNotificationsAsyncAction(userId);
        }
    }
}
