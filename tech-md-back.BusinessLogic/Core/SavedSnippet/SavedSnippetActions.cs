using AutoMapper;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Models.SavedSnippet;

namespace tech_md_back.BusinessLogic.Core.SavedSnippet
{
    public class SavedSnippetActions
    {
        protected readonly IRepository<Domain.Entities.SavedSnippet> _repository;
        protected readonly IMapper _mapper;

        public SavedSnippetActions(IRepository<Domain.Entities.SavedSnippet> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        protected async Task<IEnumerable<SavedSnippetResponseData>> ExecuteGetByUserAsyncAction(int userId)
        {
            var snippets = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<SavedSnippetResponseData>>(
                snippets.Where(s => s.UserId == userId));
        }

        protected async Task<SavedSnippetResponseData> ExecuteCreateAsyncAction(SavedSnippetCreateData data)
        {
            var snippet = _mapper.Map<Domain.Entities.SavedSnippet>(data);
            var created = await _repository.CreateAsync(snippet);
            return _mapper.Map<SavedSnippetResponseData>(created);
        }

        protected async Task<bool> ExecuteDeleteAsyncAction(int id)
        {
            var snippet = await _repository.GetByIdAsync(id);
            if (snippet == null) return false;
            await _repository.DeleteAsync(id);
            return true;
        }

        protected async Task<SavedSnippetResponseData?> ExecuteUpdateAsyncAction(int id, SavedSnippetUpdateData data)
        {
            var snippet = await _repository.GetByIdAsync(id);
            if (snippet == null) return null;

            if (data.Icon != null) snippet.Icon = data.Icon;
            if (data.Title != null) snippet.Title = data.Title;
            if (data.Description != null) snippet.Description = data.Description;
            if (data.CodeInfo != null)
            {
                if (data.CodeInfo.Language != null) snippet.Language = data.CodeInfo.Language;
                if (data.CodeInfo.LanguageShort != null) snippet.LanguageShort = data.CodeInfo.LanguageShort;
            }

            var updated = await _repository.UpdateAsync(snippet);
            return _mapper.Map<SavedSnippetResponseData>(updated);
        }

        protected async Task<int?> ExecuteGetOwnerIdAsyncAction(int id)
        {
            var snippet = await _repository.GetByIdAsync(id);
            return snippet?.UserId;
        }
    }
}
