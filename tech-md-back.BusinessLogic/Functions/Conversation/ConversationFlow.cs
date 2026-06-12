using AutoMapper;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Domain.Entities;
using tech_md_back.Models.Conversation;

namespace tech_md_back.BusinessLogic.Functions.Conversation
{
    public class ConversationService : IConversationService
    {
        private readonly IRepository<Domain.Entities.Conversation> _repository;
        private readonly IMapper _mapper;

        public ConversationService(IRepository<Domain.Entities.Conversation> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async System.Threading.Tasks.Task<IEnumerable<ConversationResponseData>> GetByUserAsync(int userId)
        {
            var conversations = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<ConversationResponseData>>(
                conversations.Where(c => c.UserId == userId));
        }

        public async System.Threading.Tasks.Task<ConversationResponseData?> GetByIdAsync(int id)
        {
            var conversation = await _repository.GetByIdAsync(id);
            return conversation == null ? null : _mapper.Map<ConversationResponseData>(conversation);
        }

        public async System.Threading.Tasks.Task<ConversationResponseData> CreateAsync(ConversationCreateData data)
        {
            var conversation = _mapper.Map<Domain.Entities.Conversation>(data);
            var created = await _repository.CreateAsync(conversation);
            return _mapper.Map<ConversationResponseData>(created);
        }

        public async System.Threading.Tasks.Task<bool> DeleteAsync(int id)
        {
            var conversation = await _repository.GetByIdAsync(id);
            if (conversation == null) return false;
            await _repository.DeleteAsync(id);
            return true;
        }
    }
}
