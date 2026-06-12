using AutoMapper;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Models.Conversation;

namespace tech_md_back.BusinessLogic.Core.Conversation
{
    public class ConversationActions
    {
        protected readonly IRepository<Domain.Entities.Conversation> _repository;
        protected readonly IMapper _mapper;

        public ConversationActions(IRepository<Domain.Entities.Conversation> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        protected async Task<IEnumerable<ConversationResponseData>> ExecuteGetByUserAsyncAction(int userId)
        {
            var conversations = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<ConversationResponseData>>(
                conversations.Where(c => c.UserId == userId));
        }

        protected async Task<ConversationResponseData?> ExecuteGetByIdAsyncAction(int id)
        {
            var conversation = await _repository.GetByIdAsync(id);
            return conversation == null ? null : _mapper.Map<ConversationResponseData>(conversation);
        }

        protected async Task<ConversationResponseData> ExecuteCreateAsyncAction(ConversationCreateData data)
        {
            var conversation = _mapper.Map<Domain.Entities.Conversation>(data);
            var created = await _repository.CreateAsync(conversation);
            return _mapper.Map<ConversationResponseData>(created);
        }

        protected async Task<bool> ExecuteDeleteAsyncAction(int id)
        {
            var conversation = await _repository.GetByIdAsync(id);
            if (conversation == null) return false;
            await _repository.DeleteAsync(id);
            return true;
        }
    }
}
