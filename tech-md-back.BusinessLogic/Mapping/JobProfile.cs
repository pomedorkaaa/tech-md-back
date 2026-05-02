using AutoMapper;
using tech_md_back.Domain.Entities;
using tech_md_back.Domain.Enums;
using tech_md_back.Models.Job;

namespace tech_md_back.BusinessLogic.Mapping
{
    public class JobProfile : Profile
    {
        public JobProfile()
        {
            CreateMap<JobCreateData, Job>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => Enum.Parse<JobType>(src.Type, true)))
                .ForMember(dest => dest.TestTaskType, opt => opt.MapFrom(src => src.TestTaskType != null ? Enum.Parse<TestTaskType>(src.TestTaskType, true) : (TestTaskType?)null))
                .ForMember(dest => dest.TestTaskDifficulty, opt => opt.MapFrom(src => src.TestTaskDifficulty != null ? Enum.Parse<Difficulty>(src.TestTaskDifficulty, true) : (Difficulty?)null))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.Now))
                .ForMember(dest => dest.ApplicantsCount, opt => opt.MapFrom(_ => 0))
                .ForMember(dest => dest.Company, opt => opt.Ignore())
                .ForMember(dest => dest.Applications, opt => opt.Ignore());

            CreateMap<JobUpdateData, Job>()
                .ForMember(dest => dest.CompanyId, opt => opt.Condition(src => src.CompanyId != null))
                .ForMember(dest => dest.SalaryMin, opt => opt.Condition(src => src.SalaryMin != null))
                .ForMember(dest => dest.SalaryMax, opt => opt.Condition(src => src.SalaryMax != null))
                .ForMember(dest => dest.IsHot, opt => opt.Condition(src => src.IsHot != null))
                .ForMember(dest => dest.Type, opt =>
                {
                    opt.PreCondition((src, dest, context) => src.Type != null);
                    opt.MapFrom(src => Enum.Parse<JobType>(src.Type!, true));
                })
                .ForMember(dest => dest.TestTaskType, opt =>
                {
                    opt.PreCondition((src, dest, context) => src.TestTaskType != null);
                    opt.MapFrom(src => Enum.Parse<TestTaskType>(src.TestTaskType!, true));
                })
                .ForMember(dest => dest.TestTaskDifficulty, opt =>
                {
                    opt.PreCondition((src, dest, context) => src.TestTaskDifficulty != null);
                    opt.MapFrom(src => Enum.Parse<Difficulty>(src.TestTaskDifficulty!, true));
                })
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<Job, JobResponseData>()
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type.ToString()))
                .ForMember(dest => dest.TestTaskType, opt => opt.MapFrom(src => src.TestTaskType != null ? src.TestTaskType.ToString() : null))
                .ForMember(dest => dest.TestTaskDifficulty, opt => opt.MapFrom(src => src.TestTaskDifficulty != null ? src.TestTaskDifficulty.ToString() : null))
                .ForMember(dest => dest.CompanyName, opt => opt.MapFrom(src => src.Company != null ? src.Company.Name : null))
                .ForMember(dest => dest.CompanyLogo, opt => opt.MapFrom(src => src.Company != null ? src.Company.Logo : null));
        }
    }
}
