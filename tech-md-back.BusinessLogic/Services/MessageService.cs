using AutoMapper;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Domain.Entities;
using tech_md_back.Models.Message;

namespace tech_md_back.BusinessLogic.Services
{
    public interface IMessageService
    {
        Task<IEnumerable<MessageResponseData>> GetByConversationAsync(int conversationId);
        Task<MessageResponseData> CreateAsync(MessageCreateData data);
        Task<MessageResponseData?> GetByIdAsync(int id);
        Task<MessageResponseData?> UpdateAsync(int id, MessageUpdateData data);
        Task<bool> DeleteAsync(int id);
    }

    public class MessageService : IMessageService
    {
        private readonly IMessageRepository _repository;
        private readonly IMapper _mapper;

        public MessageService(IMessageRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MessageResponseData>> GetByConversationAsync(int conversationId)
        {
            var messages = await _repository.GetByConversationAsync(conversationId);
            return _mapper.Map<IEnumerable<MessageResponseData>>(messages);
        }

        public async Task<MessageResponseData> CreateAsync(MessageCreateData data)
        {
            var message = _mapper.Map<Message>(data);
            var created = await _repository.CreateAsync(message);
            return _mapper.Map<MessageResponseData>(created);
        }

        public async Task<MessageResponseData?> GetByIdAsync(int id)
        {
            var message = await _repository.GetByIdAsync(id);
            return message == null ? null : _mapper.Map<MessageResponseData>(message);
        }

        public async Task<MessageResponseData?> UpdateAsync(int id, MessageUpdateData data)
        {
            var message = await _repository.GetByIdAsync(id);
            if (message == null) return null;

            if (data.Content != null) message.Content = data.Content;
            if (data.Code != null)
            {
                message.IsCode = data.Code.IsCode;
                if (data.Code.Language != null) message.CodeLanguage = data.Code.Language;
            }

            var updated = await _repository.UpdateAsync(message);
            return _mapper.Map<MessageResponseData>(updated);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var message = await _repository.GetByIdAsync(id);
            if (message == null) return false;
            await _repository.DeleteAsync(id);
            return true;
        }
    }
}
