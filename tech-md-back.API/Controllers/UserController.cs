using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;
using System.Threading.Tasks;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.Models.User;

namespace tech_md_back.API.Controllers
{
    [Route("api/user")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUserAction _userAction;

        public UserController(IUserAction userAction)
        {
            _userAction = userAction;
        }

        private int? CurrentUserId =>
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

        private bool IsAdmin => User.IsInRole("Admin");

        [HttpGet("all")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll()
        {
            var users = await _userAction.GetAllAsyncAction();
            return Ok(users);
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetCurrentUser()
        {
            if (CurrentUserId == null) return Unauthorized();
            var user = await _userAction.GetByIdAsyncAction(CurrentUserId.Value);
            return user == null ? NotFound() : Ok(user);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _userAction.GetByIdAsyncAction(id);
            return user == null ? NotFound() : Ok(user);
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] UserRegisterData data)
        {
            try
            {
                var result = await _userAction.RegisterAsyncAction(data);
                return Created($"api/user/{result.User.Id}", result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] UserLoginData data)
        {
            var result = await _userAction.LoginAsyncAction(data);
            return result == null
                ? Unauthorized(new { Message = "Invalid username or password" })
                : Ok(result);
        }

        [HttpPost("forgot-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordData data)
        {
            var origin = Request.Headers["Origin"].ToString();
            if (string.IsNullOrWhiteSpace(origin))
                origin = "http://localhost:5173";

            await _userAction.RequestPasswordResetAsyncAction(data.Email, origin);
            return Ok(new { Message = "If an account exists for that email, a reset link has been sent." });
        }

        [HttpPost("reset-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordData data)
        {
            var success = await _userAction.ResetPasswordAsyncAction(data.Token, data.NewPassword);
            return success
                ? Ok(new { Message = "Password updated. You can now sign in with the new password." })
                : BadRequest(new { Message = "This reset link is invalid or has expired." });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UserUpdateData data)
        {
            if (CurrentUserId != id && !IsAdmin)
                return Forbid();

            var updated = await _userAction.UpdateAsyncAction(id, data);
            return updated == null ? NotFound() : Ok(updated);
        }

        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordData data)
        {
            if (CurrentUserId == null) return Unauthorized();
            var success = await _userAction.ChangePasswordAsyncAction(CurrentUserId.Value, data.CurrentPassword, data.NewPassword);
            return success
                ? Ok(new { Message = "Password changed successfully" })
                : BadRequest(new { Message = "Current password is incorrect" });
        }

        [HttpDelete("me")]
        public async Task<IActionResult> DeleteMe()
        {
            if (CurrentUserId == null) return Unauthorized();
            return await _userAction.DeleteAsyncAction(CurrentUserId.Value) ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            return await _userAction.DeleteAsyncAction(id) ? NoContent() : NotFound();
        }
    }
}
