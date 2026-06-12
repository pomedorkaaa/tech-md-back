using AutoMapper;
using System.Collections.Generic;
using System.Threading.Tasks;
using tech_md_back.BusinessLogic.Core.Conversation;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Models.Conversation;

namespace tech_md_back.BusinessLogic.Functions.Conversation
{
    public class ConversationFlow : ConversationActions, IConversationAction
    {
        public ConversationFlow(IRepository<Domain.Entities.Conversation> repository, IMapper mapper)
            : base(repository, mapper)
        {
        }

        public async Task<IEnumerable<ConversationResponseData>> GetByUserAsyncAction(int userId)
        {
            return await ExecuteGetByUserAsyncAction(userId);
        }

        public async Task<ConversationResponseData?> GetByIdAsyncAction(int id)
        {
            return await ExecuteGetByIdAsyncAction(id);
        }

        public async Task<ConversationResponseData> CreateAsyncAction(ConversationCreateData data)
        {
            return await ExecuteCreateAsyncAction(data);
        }

        public async Task<bool> DeleteAsyncAction(int id)
        {
            return await ExecuteDeleteAsyncAction(id);
        }
    }
}
