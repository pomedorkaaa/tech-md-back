using tech_md_back.DataAccess.Context;
using tech_md_back.Domain.Entities;

namespace tech_md_back.DataAccess.Repositories
{
    public class TaskRepository : Repository<TaskEntity>, ITaskRepository
    {
        public TaskRepository(AppDbContext context) : base(context) { }
    }
}
