using AutoMapper;
using tech_md_back.Domain.Entities;
using tech_md_back.Models.SavedSnippet;
using tech_md_back.Models.SavedSnippet.Shared;

namespace tech_md_back.BusinessLogic.Mapping
{
    public class SavedSnippetProfile : Profile
    {
        public SavedSnippetProfile()
        {
            CreateMap<SavedSnippetCreateData, SavedSnippet>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Language, opt => opt.MapFrom(src => src.CodeInfo != null ? src.CodeInfo.Language : string.Empty))
                .ForMember(dest => dest.LanguageShort, opt => opt.MapFrom(src => src.CodeInfo != null ? src.CodeInfo.LanguageShort : string.Empty))
                .ForMember(dest => dest.User, opt => opt.Ignore());

            CreateMap<SavedSnippetUpdateData, SavedSnippet>()
                .ForMember(dest => dest.Language, opt => { opt.PreCondition(src => src.CodeInfo != null && src.CodeInfo.Language != null); opt.MapFrom(src => src.CodeInfo.Language); })
                .ForMember(dest => dest.LanguageShort, opt => { opt.PreCondition(src => src.CodeInfo != null && src.CodeInfo.LanguageShort != null); opt.MapFrom(src => src.CodeInfo.LanguageShort); })
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<SavedSnippet, SavedSnippetResponseData>()
                .ForMember(dest => dest.CodeInfo, opt => opt.MapFrom(src => new CodeInfoDto
                {
                    Language = src.Language,
                    LanguageShort = src.LanguageShort
                }));
        }
    }
}
