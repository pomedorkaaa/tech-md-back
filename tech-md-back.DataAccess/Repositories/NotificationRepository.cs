using tech_md_back.DataAccess.Context;
using tech_md_back.Domain.Entities;

namespace tech_md_back.DataAccess.Repositories
{
    public class NotificationRepository : Repository<Notification>, INotificationRepository
    {
        public NotificationRepository(AppDbContext context) : base(context) { }
    }
}
