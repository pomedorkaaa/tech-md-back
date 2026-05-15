using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.Models.Company;

namespace tech_md_back.API.Controllers
{
    [Route("api/company")]
    [ApiController]
    public class CompanyController : ControllerBase
    {
        private readonly ICompanyService _companyService;

        public CompanyController(ICompanyService companyService)
        {
            _companyService = companyService;
        }

        [HttpGet("all")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var companies = await _companyService.GetAllAsync();
            return Ok(companies);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int id)
        {
            var company = await _companyService.GetByIdAsync(id);
            return company == null ? NotFound() : Ok(company);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Employer")]
        public async Task<IActionResult> Create([FromBody] CompanyCreateData data)
        {
            var created = await _companyService.CreateAsync(data);
            return Created($"api/company/{created.Id}", created);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Employer")]
        public async Task<IActionResult> Update(int id, [FromBody] CompanyUpdateData data)
        {
            var updated = await _companyService.UpdateAsync(id, data);
            return updated == null ? NotFound() : Ok(updated);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Employer")]
        public async Task<IActionResult> Delete(int id)
        {
            return await _companyService.DeleteAsync(id) ? NoContent() : NotFound();
        }
    }
}
