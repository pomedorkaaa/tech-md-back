using AutoMapper;
using System.Collections.Generic;
using System.Threading.Tasks;
using tech_md_back.BusinessLogic.Core.SavedSnippet;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Models.SavedSnippet;

namespace tech_md_back.BusinessLogic.Functions.SavedSnippet
{
    public class SavedSnippetFlow : SavedSnippetActions, ISavedSnippetAction
    {
        public SavedSnippetFlow(IRepository<Domain.Entities.SavedSnippet> repository, IMapper mapper)
            : base(repository, mapper)
        {
        }

        public async Task<IEnumerable<SavedSnippetResponseData>> GetByUserAsyncAction(int userId)
        {
            return await ExecuteGetByUserAsyncAction(userId);
        }

        public async Task<SavedSnippetResponseData> CreateAsyncAction(SavedSnippetCreateData data)
        {
            return await ExecuteCreateAsyncAction(data);
        }

        public async Task<SavedSnippetResponseData?> UpdateAsyncAction(int id, SavedSnippetUpdateData data)
        {
            return await ExecuteUpdateAsyncAction(id, data);
        }

        public async Task<bool> DeleteAsyncAction(int id)
        {
            return await ExecuteDeleteAsyncAction(id);
        }

        public async Task<int?> GetOwnerIdAsyncAction(int id)
        {
            return await ExecuteGetOwnerIdAsyncAction(id);
        }
    }
}
