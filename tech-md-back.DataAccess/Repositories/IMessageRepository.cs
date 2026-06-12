using tech_md_back.Domain.Entities;

namespace tech_md_back.DataAccess.Repositories
{
    public interface IMessageRepository : IRepository<Message>
    {
        Task<IEnumerable<Message>> GetByConversationAsync(int conversationId);
        Task<Message?> GetByIdWithSenderAsync(int id);
    }
}
