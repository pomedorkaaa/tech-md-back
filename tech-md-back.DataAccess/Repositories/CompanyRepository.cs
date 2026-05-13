using tech_md_back.DataAccess.Context;
using tech_md_back.Domain.Entities;

namespace tech_md_back.DataAccess.Repositories
{
    public class CompanyRepository : Repository<Company>, ICompanyRepository
    {
        public CompanyRepository(AppDbContext context) : base(context) { }
    }
}
