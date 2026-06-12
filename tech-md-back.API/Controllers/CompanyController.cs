using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.Models.Company;

namespace tech_md_back.API.Controllers
{
    [Route("api/company")]
    [ApiController]
    public class CompanyController : ControllerBase
    {
        private readonly ICompanyAction _companyAction;

        public CompanyController(ICompanyAction companyAction)
        {
            _companyAction = companyAction;
        }

        [HttpGet("all")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var companies = await _companyAction.GetAllAsyncAction();
            return Ok(companies);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int id)
        {
            var company = await _companyAction.GetByIdAsyncAction(id);
            return company == null ? NotFound() : Ok(company);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Employer")]
        public async Task<IActionResult> Create([FromBody] CompanyCreateData data)
        {
            var created = await _companyAction.CreateAsyncAction(data);
            return Created($"api/company/{created.Id}", created);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Employer")]
        public async Task<IActionResult> Update(int id, [FromBody] CompanyUpdateData data)
        {
            var updated = await _companyAction.UpdateAsyncAction(id, data);
            return updated == null ? NotFound() : Ok(updated);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Employer")]
        public async Task<IActionResult> Delete(int id)
        {
            return await _companyAction.DeleteAsyncAction(id) ? NoContent() : NotFound();
        }
    }
}
