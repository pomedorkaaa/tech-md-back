namespace tech_md_back.Models.SavedSnippet
{
    public class SavedSnippetResponseData
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Icon { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
        public string LanguageShort { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
