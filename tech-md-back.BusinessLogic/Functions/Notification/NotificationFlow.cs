using System.Collections.Generic;
using System.Threading.Tasks;
using Task = System.Threading.Tasks.Task;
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
            IEmailAction emailAction)
            : base(notificationRepository, userRepository, emailAction)
        {
        }

        public async System.Threading.Tasks.Task SendNotificationAsyncAction(int userId, string title, string message)
        {
            await ExecuteSendNotificationAsyncAction(userId, title, message);
        }

        public async System.Threading.Tasks.Task SendBroadcastAsyncAction(string title, string message)
        {
            await ExecuteSendBroadcastAsyncAction(title, message);
        }

        public async System.Threading.Tasks.Task MarkAsReadAsyncAction(int notificationId)
        {
            await ExecuteMarkAsReadAsyncAction(notificationId);
        }

        public async Task<IEnumerable<Domain.Entities.Notification>> GetUserNotificationsAsyncAction(int userId)
        {
            return await ExecuteGetUserNotificationsAsyncAction(userId);
        }
    }
}
