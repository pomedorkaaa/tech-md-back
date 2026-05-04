using tech_md_back.Models.SavedSnippet.Shared;

namespace tech_md_back.Models.SavedSnippet
{
    public class SavedSnippetUpdateData
    {
        public string? Icon { get; set; }
        public string? Title { get; set; }
        public CodeInfoDto? CodeInfo { get; set; }
        public string? Description { get; set; }
    }
}
