using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Task = System.Threading.Tasks.Task;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Domain.Entities;
using tech_md_back.BusinessLogic.Interface;

namespace tech_md_back.BusinessLogic.Core.Notification
{
    public class NotificationActions
    {
        protected readonly INotificationRepository _notificationRepository;
        protected readonly IUserRepository _userRepository;
        protected readonly IEmailAction _emailAction;

        public NotificationActions(
            INotificationRepository notificationRepository,
            IUserRepository userRepository,
            IEmailAction emailAction)
        {
            _notificationRepository = notificationRepository;
            _userRepository = userRepository;
            _emailAction = emailAction;
        }

        protected async System.Threading.Tasks.Task ExecuteSendNotificationAsyncAction(int userId, string title, string message)
        {
            var notification = new Domain.Entities.Notification
            {
                UserId = userId,
                Title = title,
                Message = message,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            };

            await _notificationRepository.CreateAsync(notification);
        }

        protected async System.Threading.Tasks.Task ExecuteSendBroadcastAsyncAction(string title, string message)
        {
            var users = await _userRepository.GetAllAsync();
            var now = DateTime.UtcNow;
            foreach (var user in users)
            {
                var notification = new Domain.Entities.Notification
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

        protected async System.Threading.Tasks.Task ExecuteMarkAsReadAsyncAction(int notificationId)
        {
            var notification = await _notificationRepository.GetByIdAsync(notificationId);
            if (notification != null)
            {
                notification.IsRead = true;
                await _notificationRepository.UpdateAsync(notification);
            }
        }

        protected async Task<IEnumerable<Domain.Entities.Notification>> ExecuteGetUserNotificationsAsyncAction(int userId)
        {
            var all = await _notificationRepository.GetAllAsync();
            return all.Where(n => n.UserId == userId).OrderByDescending(n => n.CreatedAt);
        }
    }
}
