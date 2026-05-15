using AutoMapper;
using tech_md_back.Domain.Entities;
using tech_md_back.Models.ActivityLog;

namespace tech_md_back.BusinessLogic.Mapping
{
    public class ActivityLogProfile : Profile
    {
        public ActivityLogProfile()
        {
            CreateMap<ActivityLog, ActivityLogResponseData>()
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type.ToString()))
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.User != null ? src.User.Username : string.Empty));
        }
    }
}
