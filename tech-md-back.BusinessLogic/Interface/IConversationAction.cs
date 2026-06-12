using System.Collections.Generic;
using System.Threading.Tasks;
using tech_md_back.Models.Conversation;

namespace tech_md_back.BusinessLogic.Interface
{
    public interface IConversationAction
    {
        Task<IEnumerable<ConversationResponseData>> GetByUserAsyncAction(int userId);
        Task<ConversationResponseData?> GetByIdAsyncAction(int id);
        Task<ConversationResponseData> CreateAsyncAction(ConversationCreateData data);
        Task<bool> DeleteAsyncAction(int id);
    }
}
