using System;
using AutoMapper;
using tech_md_back.Domain.Entities;
using tech_md_back.Models.Company;
using tech_md_back.Models.Company.Shared;

namespace tech_md_back.BusinessLogic.Mapping
{
    public class CompanyProfile : Profile
    {
        public CompanyProfile()
        {
            CreateMap<CompanyCreateData, Company>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.EmployeesCount, opt => opt.MapFrom(src => src.Stats != null ? src.Stats.EmployeesCount : null))
                .ForMember(dest => dest.Rating, opt => opt.MapFrom(src => src.Stats != null ? src.Stats.Rating : null))
                .ForMember(dest => dest.OpenPositions, opt => opt.MapFrom(src => src.Stats != null ? src.Stats.OpenPositions : null))
                .ForMember(dest => dest.TechStack, opt => opt.MapFrom(src => src.TechStack != null ? string.Join(";", src.TechStack) : string.Empty))
                .ForMember(dest => dest.Jobs, opt => opt.Ignore());

            CreateMap<CompanyUpdateData, Company>()
                .ForMember(dest => dest.EmployeesCount, opt => { opt.PreCondition(src => src.Stats != null && src.Stats.EmployeesCount != null); opt.MapFrom(src => src.Stats.EmployeesCount); })
                .ForMember(dest => dest.Rating, opt => { opt.PreCondition(src => src.Stats != null && src.Stats.Rating != null); opt.MapFrom(src => src.Stats.Rating); })
                .ForMember(dest => dest.OpenPositions, opt => { opt.PreCondition(src => src.Stats != null && src.Stats.OpenPositions != null); opt.MapFrom(src => src.Stats.OpenPositions); })
                .ForMember(dest => dest.TechStack, opt => { opt.PreCondition(src => src.TechStack != null); opt.MapFrom(src => string.Join(";", src.TechStack)); })
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<Company, CompanyResponseData>()
                .ForMember(dest => dest.TechStack, opt => opt.MapFrom(src => string.IsNullOrEmpty(src.TechStack) ? Array.Empty<string>() : src.TechStack.Split(';', StringSplitOptions.RemoveEmptyEntries)))
                .ForMember(dest => dest.Stats, opt => opt.MapFrom(src => new StatsDto
                {
                    EmployeesCount = src.EmployeesCount,
                    Rating = src.Rating,
                    OpenPositions = src.OpenPositions
                }));
        }
    }
}
