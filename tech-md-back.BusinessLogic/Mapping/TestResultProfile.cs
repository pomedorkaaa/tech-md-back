using AutoMapper;
using tech_md_back.Domain.Entities;
using tech_md_back.Models.TestResult;
using tech_md_back.Models.TestResult.Shared;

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
                .ForMember(dest => dest.Candidate, opt => opt.MapFrom(src => new CandidateDto
                {
                    Name = src.User != null ? src.User.Username : null,
                    Role = src.User != null ? src.User.Role.ToString() : null,
                    Avatar = src.User != null ? src.User.Avatar : null
                }));
        }
    }
}
