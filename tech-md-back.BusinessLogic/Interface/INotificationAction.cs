using System.Collections.Generic;
using System.Threading.Tasks;
using tech_md_back.Domain.Entities;

namespace tech_md_back.BusinessLogic.Interface
{
    public interface INotificationAction
    {
        Task SendNotificationAsyncAction(int userId, string title, string message);
        Task SendBroadcastAsyncAction(string title, string message);
        Task MarkAsReadAsyncAction(int notificationId);
        Task<IEnumerable<Domain.Entities.Notification>> GetUserNotificationsAsyncAction(int userId);
    }
}
