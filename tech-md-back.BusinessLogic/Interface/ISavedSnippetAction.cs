using System.Collections.Generic;
using System.Threading.Tasks;
using tech_md_back.Models.SavedSnippet;

namespace tech_md_back.BusinessLogic.Interface
{
    public interface ISavedSnippetAction
    {
        Task<IEnumerable<SavedSnippetResponseData>> GetByUserAsyncAction(int userId);
        Task<SavedSnippetResponseData> CreateAsyncAction(SavedSnippetCreateData data);
        Task<SavedSnippetResponseData?> UpdateAsyncAction(int id, SavedSnippetUpdateData data);
        Task<bool> DeleteAsyncAction(int id);
        Task<int?> GetOwnerIdAsyncAction(int id);
    }
}
