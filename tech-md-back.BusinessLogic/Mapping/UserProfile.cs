using AutoMapper;
using tech_md_back.Domain.Entities;
using tech_md_back.Domain.Enums;
using tech_md_back.Models.User;
using tech_md_back.Models.User.Shared;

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
                .ForMember(dest => dest.Title, opt => { opt.PreCondition(src => src.Profile != null && src.Profile.Title != null); opt.MapFrom(src => src.Profile.Title); })
                .ForMember(dest => dest.Location, opt => { opt.PreCondition(src => src.Profile != null && src.Profile.Location != null); opt.MapFrom(src => src.Profile.Location); })
                .ForMember(dest => dest.Avatar, opt => { opt.PreCondition(src => src.Profile != null && src.Profile.Avatar != null); opt.MapFrom(src => src.Profile.Avatar); })
                .ForMember(dest => dest.CodingScore, opt => { opt.PreCondition(src => src.Profile != null && src.Profile.CodingScore != null); opt.MapFrom(src => src.Profile.CodingScore); })
                .ForMember(dest => dest.SolvedTasks, opt => { opt.PreCondition(src => src.Profile != null && src.Profile.SolvedTasks != null); opt.MapFrom(src => src.Profile.SolvedTasks); })
                .ForMember(dest => dest.Rank, opt => { opt.PreCondition(src => src.Profile != null && src.Profile.Rank != null); opt.MapFrom(src => src.Profile.Rank); })
                .ForMember(dest => dest.Verified, opt => { opt.PreCondition(src => src.Profile != null); opt.MapFrom(src => src.Profile.Verified); })
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<User, UserResponseData>()
                .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role.ToString()))
                .ForMember(dest => dest.Profile, opt => opt.MapFrom(src => new ProfileDto
                {
                    Title = src.Title,
                    Location = src.Location,
                    Avatar = src.Avatar,
                    CodingScore = src.CodingScore,
                    SolvedTasks = src.SolvedTasks,
                    Rank = src.Rank,
                    Verified = src.Verified
                }));
        }
    }
}
