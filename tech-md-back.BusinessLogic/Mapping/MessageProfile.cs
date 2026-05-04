using AutoMapper;
using tech_md_back.Domain.Entities;
using tech_md_back.Models.Message;
using tech_md_back.Models.Message.Shared;

namespace tech_md_back.BusinessLogic.Mapping
{
    public class MessageProfile : Profile
    {
        public MessageProfile()
        {
            CreateMap<MessageCreateData, Message>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Timestamp, opt => opt.MapFrom(_ => DateTime.Now))
                .ForMember(dest => dest.IsCode, opt => opt.MapFrom(src => src.Code != null && src.Code.IsCode))
                .ForMember(dest => dest.CodeLanguage, opt => opt.MapFrom(src => src.Code != null ? src.Code.Language : null))
                .ForMember(dest => dest.Conversation, opt => opt.Ignore())
                .ForMember(dest => dest.Sender, opt => opt.Ignore());

            CreateMap<Message, MessageResponseData>()
                .ForMember(dest => dest.SenderName, opt => opt.MapFrom(src => src.Sender != null ? src.Sender.Username : null))
                .ForMember(dest => dest.Code, opt => opt.MapFrom(src => new CodeDto
                {
                    IsCode = src.IsCode,
                    Language = src.CodeLanguage
                }));
        }
    }
}
