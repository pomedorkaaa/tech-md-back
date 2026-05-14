using tech_md_back.Models.Message;

namespace tech_md_back.BusinessLogic.Interface
{
    public interface IMessageService
    {
        Task<IEnumerable<MessageResponseData>> GetByConversationAsync(int conversationId);
        Task<MessageResponseData> CreateAsync(MessageCreateData data);
    }
}
