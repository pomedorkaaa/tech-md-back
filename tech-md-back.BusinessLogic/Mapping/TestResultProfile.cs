using AutoMapper;
using tech_md_back.Domain.Entities;
using tech_md_back.Models.TestResult;

namespace tech_md_back.BusinessLogic.Mapping
{
    public class TestResultProfile : Profile
    {
        public TestResultProfile()
        {
            CreateMap<TestResultCreateData, TestResult>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.SubmittedAt, opt => opt.MapFrom(_ => DateTime.Now))
                .ForMember(dest => dest.User, opt => opt.Ignore())
                .ForMember(dest => dest.Task, opt => opt.Ignore());

            CreateMap<TestResult, TestResultResponseData>()
                .ForMember(dest => dest.CandidateName, opt => opt.MapFrom(src => src.User != null ? src.User.Username : null))
                .ForMember(dest => dest.CandidateRole, opt => opt.MapFrom(src => src.User != null ? src.User.Role.ToString() : null))
                .ForMember(dest => dest.Avatar, opt => opt.MapFrom(src => src.User != null ? src.User.Avatar : null));
        }
    }
}
