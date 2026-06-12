using AutoMapper;
using System.Collections.Generic;
using System.Threading.Tasks;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Models.Message;

namespace tech_md_back.BusinessLogic.Core.Message
{
    public class MessageActions
    {
        protected readonly IMessageRepository _repository;
        protected readonly IMapper _mapper;

        public MessageActions(IMessageRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        protected async Task<IEnumerable<MessageResponseData>> ExecuteGetByConversationAsyncAction(int conversationId)
        {
            var messages = await _repository.GetByConversationAsync(conversationId);
            return _mapper.Map<IEnumerable<MessageResponseData>>(messages);
        }

        protected async Task<MessageResponseData> ExecuteCreateAsyncAction(MessageCreateData data)
        {
            var message = _mapper.Map<Domain.Entities.Message>(data);
            var created = await _repository.CreateAsync(message);
            var withSender = await _repository.GetByIdWithSenderAsync(created.Id) ?? created;
            return _mapper.Map<MessageResponseData>(withSender);
        }

        protected async Task<MessageResponseData?> ExecuteGetByIdAsyncAction(int id)
        {
            var message = await _repository.GetByIdWithSenderAsync(id);
            return message == null ? null : _mapper.Map<MessageResponseData>(message);
        }

        protected async Task<MessageResponseData?> ExecuteUpdateAsyncAction(int id, MessageUpdateData data)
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
            var withSender = await _repository.GetByIdWithSenderAsync(updated.Id) ?? updated;
            return _mapper.Map<MessageResponseData>(withSender);
        }

        protected async Task<bool> ExecuteDeleteAsyncAction(int id)
        {
            var message = await _repository.GetByIdAsync(id);
            if (message == null) return false;
            await _repository.DeleteAsync(id);
            return true;
        }
    }
}
