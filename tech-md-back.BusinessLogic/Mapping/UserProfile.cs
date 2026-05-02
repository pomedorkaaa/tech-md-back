using AutoMapper;
using tech_md_back.Domain.Entities;
using tech_md_back.Domain.Enums;
using tech_md_back.Models.User;

namespace tech_md_back.BusinessLogic.Mapping
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<UserRegisterData, User>()
                .ForMember(dest => dest.Role, opt => opt.MapFrom(src => Enum.Parse<UserRole>(src.Role, true)))
                .ForMember(dest => dest.RegisteredOn, opt => opt.MapFrom(_ => DateTime.Now))
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Applications, opt => opt.Ignore())
                .ForMember(dest => dest.SavedSnippets, opt => opt.Ignore())
                .ForMember(dest => dest.Conversations, opt => opt.Ignore())
                .ForMember(dest => dest.Messages, opt => opt.Ignore())
                .ForMember(dest => dest.TestResults, opt => opt.Ignore())
                .ForMember(dest => dest.ActivityLogs, opt => opt.Ignore());

            CreateMap<UserUpdateData, User>()
                .ForMember(dest => dest.Verified, opt => opt.Condition(src => src.Verified != null))
                .ForMember(dest => dest.CodingScore, opt => opt.Condition(src => src.CodingScore != null))
                .ForMember(dest => dest.SolvedTasks, opt => opt.Condition(src => src.SolvedTasks != null))
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<User, UserResponseData>()
                .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role.ToString()));
        }
    }
}
