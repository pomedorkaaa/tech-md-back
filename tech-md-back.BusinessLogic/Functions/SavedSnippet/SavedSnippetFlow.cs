using AutoMapper;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Domain.Entities;
using tech_md_back.Models.SavedSnippet;

namespace tech_md_back.BusinessLogic.Functions.SavedSnippet
{
    public class SavedSnippetService : ISavedSnippetService
    {
        private readonly IRepository<Domain.Entities.SavedSnippet> _repository;
        private readonly IMapper _mapper;

        public SavedSnippetService(IRepository<Domain.Entities.SavedSnippet> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async System.Threading.Tasks.Task<IEnumerable<SavedSnippetResponseData>> GetByUserAsync(int userId)
        {
            var snippets = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<SavedSnippetResponseData>>(
                snippets.Where(s => s.UserId == userId));
        }

        public async System.Threading.Tasks.Task<SavedSnippetResponseData> CreateAsync(SavedSnippetCreateData data)
        {
            var snippet = _mapper.Map<Domain.Entities.SavedSnippet>(data);
            var created = await _repository.CreateAsync(snippet);
            return _mapper.Map<SavedSnippetResponseData>(created);
        }

        public async System.Threading.Tasks.Task<bool> DeleteAsync(int id)
        {
            var snippet = await _repository.GetByIdAsync(id);
            if (snippet == null) return false;
            await _repository.DeleteAsync(id);
            return true;
        }

        public async System.Threading.Tasks.Task<int?> GetOwnerIdAsync(int id)
        {
            var snippet = await _repository.GetByIdAsync(id);
            return snippet?.UserId;
        }
    }
}
