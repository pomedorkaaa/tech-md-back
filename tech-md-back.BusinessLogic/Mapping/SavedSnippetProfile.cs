using AutoMapper;
using tech_md_back.Domain.Entities;
using tech_md_back.Models.SavedSnippet;

namespace tech_md_back.BusinessLogic.Mapping
{
    public class SavedSnippetProfile : Profile
    {
        public SavedSnippetProfile()
        {
            CreateMap<SavedSnippetCreateData, SavedSnippet>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.User, opt => opt.Ignore());

            CreateMap<SavedSnippet, SavedSnippetResponseData>();
        }
    }
}
