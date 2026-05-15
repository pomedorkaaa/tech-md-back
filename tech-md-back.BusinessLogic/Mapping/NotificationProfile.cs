using AutoMapper;
using tech_md_back.Domain.Entities;
using tech_md_back.Models.Notification;

namespace tech_md_back.BusinessLogic.Mapping
{
    public class NotificationProfile : Profile
    {
        public NotificationProfile()
        {
            CreateMap<Notification, NotificationResponseData>();
        }
    }
}
