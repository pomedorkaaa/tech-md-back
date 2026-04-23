using AutoMapper;
using tech_md_back.Domain.Entities;
using tech_md_back.Models.Company;

namespace tech_md_back.BusinessLogic.Mapping
{
    public class CompanyProfile : Profile
    {
        public CompanyProfile()
        {
            CreateMap<CompanyCreateData, Company>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Jobs, opt => opt.Ignore());

            CreateMap<CompanyUpdateData, Company>()
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<Company, CompanyResponseData>();
        }
    }
}
