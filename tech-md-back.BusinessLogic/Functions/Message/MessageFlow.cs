using AutoMapper;
using System.Collections.Generic;
using System.Threading.Tasks;
using tech_md_back.BusinessLogic.Core.Message;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Models.Message;

namespace tech_md_back.BusinessLogic.Functions.Message
{
    public class MessageFlow : MessageActions, IMessageAction
    {
        public MessageFlow(IMessageRepository repository, IMapper mapper)
            : base(repository, mapper)
        {
        }

        public async Task<IEnumerable<MessageResponseData>> GetByConversationAsyncAction(int conversationId)
        {
            return await ExecuteGetByConversationAsyncAction(conversationId);
        }

        public async Task<MessageResponseData> CreateAsyncAction(MessageCreateData data)
        {
            return await ExecuteCreateAsyncAction(data);
        }

        public async Task<MessageResponseData?> GetByIdAsyncAction(int id)
        {
            return await ExecuteGetByIdAsyncAction(id);
        }

        public async Task<MessageResponseData?> UpdateAsyncAction(int id, MessageUpdateData data)
        {
            return await ExecuteUpdateAsyncAction(id, data);
        }

        public async Task<bool> DeleteAsyncAction(int id)
        {
            return await ExecuteDeleteAsyncAction(id);
        }
    }
}
