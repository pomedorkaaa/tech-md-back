using Microsoft.EntityFrameworkCore;
using tech_md_back.DataAccess.Context;
using tech_md_back.Domain.Entities;

namespace tech_md_back.DataAccess.Repositories
{
    public class MessageRepository : Repository<Message>, IMessageRepository
    {
        public MessageRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Message>> GetByConversationAsync(int conversationId)
        {
            return await _dbSet
                .Where(m => m.ConversationId == conversationId)
                .OrderBy(m => m.Timestamp)
                .ToListAsync();
        }
    }
}
