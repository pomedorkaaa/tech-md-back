using AutoMapper;
using tech_md_back.Domain.Entities;
using tech_md_back.Domain.Enums;
using tech_md_back.Models.Task;

namespace tech_md_back.BusinessLogic.Mapping
{
    public class TaskProfile : Profile
    {
        public TaskProfile()
        {
            CreateMap<TaskCreateData, TaskEntity>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Difficulty, opt => opt.MapFrom(src => Enum.Parse<Difficulty>(src.Difficulty, true)))
                .ForMember(dest => dest.SolvedCount, opt => opt.MapFrom(_ => 0))
                .ForMember(dest => dest.TestResults, opt => opt.Ignore());

            CreateMap<TaskUpdateData, TaskEntity>()
                .ForMember(dest => dest.Difficulty, opt =>
                {
                    opt.PreCondition((src, dest, context) => src.Difficulty != null);
                    opt.MapFrom(src => Enum.Parse<Difficulty>(src.Difficulty!, true));
                })
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<TaskEntity, TaskResponseData>()
                .ForMember(dest => dest.Difficulty, opt => opt.MapFrom(src => src.Difficulty.ToString()));
        }
    }
}
