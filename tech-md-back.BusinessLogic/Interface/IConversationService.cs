using tech_md_back.Models.Conversation;

namespace tech_md_back.BusinessLogic.Interface
{
    public interface IConversationService
    {
        Task<IEnumerable<ConversationResponseData>> GetByUserAsync(int userId);
        Task<ConversationResponseData?> GetByIdAsync(int id);
        Task<ConversationResponseData> CreateAsync(ConversationCreateData data);
        Task<bool> DeleteAsync(int id);
    }
}
