using AutoMapper;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Domain.Entities;
using tech_md_back.Models.Conversation;

namespace tech_md_back.BusinessLogic.Services
{
    public interface IConversationService
    {
        Task<IEnumerable<ConversationResponseData>> GetAllAsync();
        Task<ConversationResponseData?> GetByIdAsync(int id);
        Task<ConversationResponseData> CreateAsync(ConversationCreateData data);
        Task<ConversationResponseData?> UpdateAsync(int id, ConversationUpdateData data);
        Task<bool> DeleteAsync(int id);
    }

    public class ConversationService : IConversationService
    {
        private readonly IRepository<Conversation> _repository;
        private readonly IMapper _mapper;

        public ConversationService(IRepository<Conversation> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ConversationResponseData>> GetAllAsync()
        {
            var conversations = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<ConversationResponseData>>(conversations);
        }

        public async Task<ConversationResponseData?> GetByIdAsync(int id)
        {
            var conversation = await _repository.GetByIdAsync(id);
            return conversation == null ? null : _mapper.Map<ConversationResponseData>(conversation);
        }

        public async Task<ConversationResponseData> CreateAsync(ConversationCreateData data)
        {
            var conversation = _mapper.Map<Conversation>(data);
            var created = await _repository.CreateAsync(conversation);
            return _mapper.Map<ConversationResponseData>(created);
        }

        public async Task<ConversationResponseData?> UpdateAsync(int id, ConversationUpdateData data)
        {
            var conversation = await _repository.GetByIdAsync(id);
            if (conversation == null) return null;

            if (data.LastMessage != null) conversation.LastMessage = data.LastMessage;
            if (data.LastMessageTime != null) conversation.LastMessageTime = data.LastMessageTime.Value;
            if (data.Unread != null) conversation.Unread = data.Unread.Value;

            var updated = await _repository.UpdateAsync(conversation);
            return _mapper.Map<ConversationResponseData>(updated);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var conversation = await _repository.GetByIdAsync(id);
            if (conversation == null) return false;
            await _repository.DeleteAsync(id);
            return true;
        }
    }
}
