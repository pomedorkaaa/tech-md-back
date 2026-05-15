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
            var withSender = await _repository.GetByIdWithSenderAsync(created.Id) ?? created;
            return _mapper.Map<MessageResponseData>(withSender);
        }
    }
}
