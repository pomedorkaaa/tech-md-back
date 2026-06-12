using tech_md_back.Models.SavedSnippet;

namespace tech_md_back.BusinessLogic.Interface
{
    public interface ISavedSnippetService
    {
        Task<IEnumerable<SavedSnippetResponseData>> GetByUserAsync(int userId);
        Task<SavedSnippetResponseData> CreateAsync(SavedSnippetCreateData data);
        Task<SavedSnippetResponseData?> UpdateAsync(int id, SavedSnippetUpdateData data);
        Task<bool> DeleteAsync(int id);
        Task<int?> GetOwnerIdAsync(int id);
    }
}
