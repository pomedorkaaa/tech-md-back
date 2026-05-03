using System;
using AutoMapper;
using tech_md_back.Domain.Entities;
using tech_md_back.Domain.Enums;
using tech_md_back.Models.Job;
using tech_md_back.Models.Job.Shared;

namespace tech_md_back.BusinessLogic.Mapping
{
    public class JobProfile : Profile
    {
        public JobProfile()
        {
            CreateMap<JobCreateData, Job>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.SalaryMin, opt => opt.MapFrom(src => src.Salary != null ? src.Salary.Min : 0))
                .ForMember(dest => dest.SalaryMax, opt => opt.MapFrom(src => src.Salary != null ? src.Salary.Max : 0))
                .ForMember(dest => dest.SalaryCurrency, opt => opt.MapFrom(src => src.Salary != null ? src.Salary.Currency : "MDL"))
                .ForMember(dest => dest.Requirements, opt => opt.MapFrom(src => src.Requirements != null ? string.Join(";", src.Requirements) : string.Empty))
                .ForMember(dest => dest.Benefits, opt => opt.MapFrom(src => src.Benefits != null ? string.Join(";", src.Benefits) : string.Empty))
                .ForMember(dest => dest.TechStack, opt => opt.MapFrom(src => src.TechStack != null ? string.Join(";", src.TechStack) : string.Empty))
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => Enum.Parse<JobType>(src.Type, true)))
                .ForMember(dest => dest.TestTaskType, opt => opt.MapFrom(src => src.TestTask != null && !string.IsNullOrEmpty(src.TestTask.Type) ? Enum.Parse<TestTaskType>(src.TestTask.Type, true) : (TestTaskType?)null))
                .ForMember(dest => dest.TestTaskTitle, opt => opt.MapFrom(src => src.TestTask != null ? src.TestTask.Title : null))
                .ForMember(dest => dest.TestTaskDescription, opt => opt.MapFrom(src => src.TestTask != null ? src.TestTask.Description : null))
                .ForMember(dest => dest.TestTaskDifficulty, opt => opt.MapFrom(src => src.TestTask != null && !string.IsNullOrEmpty(src.TestTask.Difficulty) ? Enum.Parse<Difficulty>(src.TestTask.Difficulty, true) : (Difficulty?)null))
                .ForMember(dest => dest.TestTaskTimeLimit, opt => opt.MapFrom(src => src.TestTask != null ? src.TestTask.TimeLimit : null))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.Now))
                .ForMember(dest => dest.ApplicantsCount, opt => opt.MapFrom(_ => 0))
                .ForMember(dest => dest.Company, opt => opt.Ignore())
                .ForMember(dest => dest.Applications, opt => opt.Ignore());

            CreateMap<JobUpdateData, Job>()
                .ForMember(dest => dest.CompanyId, opt => opt.Condition(src => src.CompanyId != null))
                .ForMember(dest => dest.SalaryMin, opt => { opt.PreCondition(src => src.Salary != null); opt.MapFrom(src => src.Salary.Min); })
                .ForMember(dest => dest.SalaryMax, opt => { opt.PreCondition(src => src.Salary != null); opt.MapFrom(src => src.Salary.Max); })
                .ForMember(dest => dest.SalaryCurrency, opt => { opt.PreCondition(src => src.Salary != null && src.Salary.Currency != null); opt.MapFrom(src => src.Salary.Currency); })
                .ForMember(dest => dest.Requirements, opt => { opt.PreCondition(src => src.Requirements != null); opt.MapFrom(src => string.Join(";", src.Requirements)); })
                .ForMember(dest => dest.Benefits, opt => { opt.PreCondition(src => src.Benefits != null); opt.MapFrom(src => string.Join(";", src.Benefits)); })
                .ForMember(dest => dest.TechStack, opt => { opt.PreCondition(src => src.TechStack != null); opt.MapFrom(src => string.Join(";", src.TechStack)); })
                .ForMember(dest => dest.IsHot, opt => opt.Condition(src => src.IsHot != null))
                .ForMember(dest => dest.Type, opt =>
                {
                    opt.PreCondition((src, dest, context) => src.Type != null);
                    opt.MapFrom(src => Enum.Parse<JobType>(src.Type!, true));
                })
                .ForMember(dest => dest.TestTaskType, opt =>
                {
                    opt.PreCondition((src, dest, context) => src.TestTask != null && !string.IsNullOrEmpty(src.TestTask.Type));
                    opt.MapFrom(src => Enum.Parse<TestTaskType>(src.TestTask.Type!, true));
                })
                .ForMember(dest => dest.TestTaskTitle, opt => { opt.PreCondition(src => src.TestTask != null && src.TestTask.Title != null); opt.MapFrom(src => src.TestTask.Title); })
                .ForMember(dest => dest.TestTaskDescription, opt => { opt.PreCondition(src => src.TestTask != null && src.TestTask.Description != null); opt.MapFrom(src => src.TestTask.Description); })
                .ForMember(dest => dest.TestTaskDifficulty, opt =>
                {
                    opt.PreCondition((src, dest, context) => src.TestTask != null && !string.IsNullOrEmpty(src.TestTask.Difficulty));
                    opt.MapFrom(src => Enum.Parse<Difficulty>(src.TestTask.Difficulty!, true));
                })
                .ForMember(dest => dest.TestTaskTimeLimit, opt => { opt.PreCondition(src => src.TestTask != null && src.TestTask.TimeLimit != null); opt.MapFrom(src => src.TestTask.TimeLimit); })
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<Job, JobResponseData>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id.ToString()))
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type.ToString().ToLower()))
                .ForMember(dest => dest.Requirements, opt => opt.MapFrom(src => string.IsNullOrEmpty(src.Requirements) ? Array.Empty<string>() : src.Requirements.Split(';', StringSplitOptions.RemoveEmptyEntries)))
                .ForMember(dest => dest.Benefits, opt => opt.MapFrom(src => string.IsNullOrEmpty(src.Benefits) ? Array.Empty<string>() : src.Benefits.Split(';', StringSplitOptions.RemoveEmptyEntries)))
                .ForMember(dest => dest.TechStack, opt => opt.MapFrom(src => string.IsNullOrEmpty(src.TechStack) ? Array.Empty<string>() : src.TechStack.Split(';', StringSplitOptions.RemoveEmptyEntries)))
                .ForMember(dest => dest.Company, opt => opt.MapFrom(src => new CompanyDto 
                { 
                    Id = src.CompanyId.ToString(), 
                    Name = src.Company != null ? src.Company.Name : "Unknown", 
                    Logo = src.Company != null ? src.Company.Logo : "🏢" 
                }))
                .ForMember(dest => dest.Salary, opt => opt.MapFrom(src => new SalaryDto 
                { 
                    Min = src.SalaryMin, 
                    Max = src.SalaryMax, 
                    Currency = src.SalaryCurrency 
                }))
                .ForMember(dest => dest.TestTask, opt => opt.MapFrom(src => src.TestTaskType == null ? null : new TestTaskDto 
                { 
                    Type = src.TestTaskType.ToString().ToLower(), 
                    Title = src.TestTaskTitle ?? string.Empty, 
                    Description = src.TestTaskDescription ?? string.Empty, 
                    Difficulty = src.TestTaskDifficulty != null ? src.TestTaskDifficulty.ToString() : "Medium", 
                    TimeLimit = src.TestTaskTimeLimit 
                }));
        }
    }
}
