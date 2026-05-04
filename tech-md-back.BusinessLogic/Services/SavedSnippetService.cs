using AutoMapper;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Domain.Entities;
using tech_md_back.Models.SavedSnippet;

namespace tech_md_back.BusinessLogic.Services
{
    public interface ISavedSnippetService
    {
        Task<IEnumerable<SavedSnippetResponseData>> GetAllAsync();
        Task<SavedSnippetResponseData?> GetByIdAsync(int id);
        Task<IEnumerable<SavedSnippetResponseData>> GetByUserIdAsync(int userId);
        Task<SavedSnippetResponseData> CreateAsync(SavedSnippetCreateData data);
        Task<SavedSnippetResponseData?> UpdateAsync(int id, SavedSnippetUpdateData data);
        Task<bool> DeleteAsync(int id);
    }

    public class SavedSnippetService : ISavedSnippetService
    {
        private readonly IRepository<SavedSnippet> _repository;
        private readonly IMapper _mapper;

        public SavedSnippetService(IRepository<SavedSnippet> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SavedSnippetResponseData>> GetAllAsync()
        {
            var snippets = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<SavedSnippetResponseData>>(snippets);
        }

        public async Task<SavedSnippetResponseData?> GetByIdAsync(int id)
        {
            var snippet = await _repository.GetByIdAsync(id);
            return snippet == null ? null : _mapper.Map<SavedSnippetResponseData>(snippet);
        }

        public async Task<IEnumerable<SavedSnippetResponseData>> GetByUserIdAsync(int userId)
        {
            var snippets = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<SavedSnippetResponseData>>(snippets.Where(s => s.UserId == userId));
        }

        public async Task<SavedSnippetResponseData> CreateAsync(SavedSnippetCreateData data)
        {
            var snippet = _mapper.Map<SavedSnippet>(data);
            var created = await _repository.CreateAsync(snippet);
            return _mapper.Map<SavedSnippetResponseData>(created);
        }

        public async Task<SavedSnippetResponseData?> UpdateAsync(int id, SavedSnippetUpdateData data)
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

        public async Task<bool> DeleteAsync(int id)
        {
            var snippet = await _repository.GetByIdAsync(id);
            if (snippet == null) return false;
            await _repository.DeleteAsync(id);
            return true;
        }
    }
}
