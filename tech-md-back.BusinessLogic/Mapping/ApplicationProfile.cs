using AutoMapper;
using tech_md_back.Domain.Entities;
using tech_md_back.Domain.Enums;
using tech_md_back.Models.Application;

namespace tech_md_back.BusinessLogic.Mapping
{
    public class ApplicationProfile : Profile
    {
        public ApplicationProfile()
        {
            CreateMap<ApplicationCreateData, Application>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.MapFrom(_ => ApplicationStatus.Pending))
                .ForMember(dest => dest.AppliedAt, opt => opt.MapFrom(_ => DateTime.Now))
                .ForMember(dest => dest.User, opt => opt.Ignore())
                .ForMember(dest => dest.Job, opt => opt.Ignore());

            CreateMap<ApplicationUpdateData, Application>()
                .ForMember(dest => dest.Status, opt =>
                {
                    opt.PreCondition((src, dest, context) => src.Status != null);
                    opt.MapFrom(src => Enum.Parse<ApplicationStatus>(src.Status!, true));
                })
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<Application, ApplicationResponseData>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.JobTitle, opt => opt.MapFrom(src => src.Job != null ? src.Job.Title : null))
                .ForMember(dest => dest.CompanyName, opt => opt.MapFrom(src => src.Job != null && src.Job.Company != null ? src.Job.Company.Name : null));
        }
    }
}
