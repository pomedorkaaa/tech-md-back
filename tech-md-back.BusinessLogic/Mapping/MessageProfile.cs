using AutoMapper;
using tech_md_back.Domain.Entities;
using tech_md_back.Models.Message;

namespace tech_md_back.BusinessLogic.Mapping
{
    public class MessageProfile : Profile
    {
        public MessageProfile()
        {
            CreateMap<MessageCreateData, Message>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Timestamp, opt => opt.MapFrom(_ => DateTime.Now))
                .ForMember(dest => dest.Conversation, opt => opt.Ignore())
                .ForMember(dest => dest.Sender, opt => opt.Ignore());

            CreateMap<Message, MessageResponseData>()
                .ForMember(dest => dest.SenderName, opt => opt.MapFrom(src => src.Sender != null ? src.Sender.Username : null));
        }
    }
}
