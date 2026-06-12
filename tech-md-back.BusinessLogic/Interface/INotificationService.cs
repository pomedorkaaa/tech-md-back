using tech_md_back.Domain.Entities;

namespace tech_md_back.BusinessLogic.Interface
{
    public interface INotificationService
    {
        System.Threading.Tasks.Task SendNotificationAsync(int userId, string title, string message);
        System.Threading.Tasks.Task SendBroadcastAsync(string title, string message);
        System.Threading.Tasks.Task MarkAsReadAsync(int notificationId);
        System.Threading.Tasks.Task<IEnumerable<Notification>> GetUserNotificationsAsync(int userId);
    }
}
