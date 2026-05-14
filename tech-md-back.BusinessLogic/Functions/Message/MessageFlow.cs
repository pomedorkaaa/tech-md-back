using AutoMapper;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Domain.Entities;
using tech_md_back.Models.Message;

namespace tech_md_back.BusinessLogic.Functions.Message
{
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
            var message = _mapper.Map<Domain.Entities.Message>(data);
            var created = await _repository.CreateAsync(message);
            return _mapper.Map<MessageResponseData>(created);
        }

        public async Task<MessageResponseData?> GetByIdAsync(int id)
        {
            var message = await _repository.GetByIdAsync(id);
            return message == null ? null : _mapper.Map<MessageResponseData>(message);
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
