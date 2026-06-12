using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.Models.TestResult;

namespace tech_md_back.API.Controllers
{
    [Route("api/testresult")]
    [ApiController]
    [Authorize]
    public class TestResultController : ControllerBase
    {
        private readonly ITestResultAction _testResultAction;

        public TestResultController(ITestResultAction testResultAction)
        {
            _testResultAction = testResultAction;
        }

        private int? CurrentUserId =>
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

        private bool IsAdminOrEmployer => User.IsInRole("Admin") || User.IsInRole("Employer");

        [HttpGet("all")]
        [Authorize(Roles = "Admin,Employer")]
        public async Task<IActionResult> GetAll()
        {
            var results = await _testResultAction.GetAllAsyncAction();
            return Ok(results);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _testResultAction.GetByIdAsyncAction(id);
            if (result == null) return NotFound();
            // Candidate can only view their own result
            if (!IsAdminOrEmployer && CurrentUserId != result.UserId) return Forbid();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TestResultCreateData data)
        {
            if (CurrentUserId == null) return Unauthorized();
            // Force userId to current user
            data.UserId = CurrentUserId.Value;

            var created = await _testResultAction.CreateAsyncAction(data);
            return Created($"api/testresult/{created.Id}", created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] TestResultUpdateData data)
        {
            var updated = await _testResultAction.UpdateAsyncAction(id, data);
            return updated == null ? NotFound() : Ok(updated);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            return await _testResultAction.DeleteAsyncAction(id) ? NoContent() : NotFound();
        }
    }
}
