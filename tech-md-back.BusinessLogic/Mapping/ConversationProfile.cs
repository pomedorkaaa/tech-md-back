using AutoMapper;
using tech_md_back.Domain.Entities;
using tech_md_back.Models.Conversation;
using tech_md_back.Models.Conversation.Shared;

namespace tech_md_back.BusinessLogic.Mapping
{
    public class ConversationProfile : Profile
    {
        public ConversationProfile()
        {
            CreateMap<ConversationCreateData, Conversation>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.JobTitle, opt => opt.MapFrom(src => src.JobInfo != null ? src.JobInfo.JobTitle : string.Empty))
                .ForMember(dest => dest.CompanyName, opt => opt.MapFrom(src => src.JobInfo != null ? src.JobInfo.CompanyName : string.Empty))
                .ForMember(dest => dest.LastMessage, opt => opt.MapFrom(_ => string.Empty))
                .ForMember(dest => dest.LastMessageTime, opt => opt.MapFrom(_ => DateTime.Now))
                .ForMember(dest => dest.Unread, opt => opt.MapFrom(_ => false))
                .ForMember(dest => dest.User, opt => opt.Ignore())
                .ForMember(dest => dest.Messages, opt => opt.Ignore());

            CreateMap<ConversationUpdateData, Conversation>()
                .ForMember(dest => dest.Unread, opt => opt.Condition(src => src.Unread != null))
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<Conversation, ConversationResponseData>()
                .ForMember(dest => dest.JobInfo, opt => opt.MapFrom(src => new JobInfoDto
                {
                    JobTitle = src.JobTitle,
                    CompanyName = src.CompanyName
                }));
        }
    }
}
