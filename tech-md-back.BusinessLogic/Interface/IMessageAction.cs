using System.Collections.Generic;
using System.Threading.Tasks;
using tech_md_back.Models.Message;

namespace tech_md_back.BusinessLogic.Interface
{
    public interface IMessageAction
    {
        Task<IEnumerable<MessageResponseData>> GetByConversationAsyncAction(int conversationId);
        Task<MessageResponseData> CreateAsyncAction(MessageCreateData data);
        Task<MessageResponseData?> GetByIdAsyncAction(int id);
        Task<MessageResponseData?> UpdateAsyncAction(int id, MessageUpdateData data);
        Task<bool> DeleteAsyncAction(int id);
    }
}
