using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.Models.User;

namespace tech_md_back.API.Controllers
{
    [Route("api/user")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        private int? CurrentUserId =>
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

        private bool IsAdmin => User.IsInRole("Admin");

        [HttpGet("all")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll()
        {
            var users = await _userService.GetAllAsync();
            return Ok(users);
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetCurrentUser()
        {
            if (CurrentUserId == null) return Unauthorized();
            var user = await _userService.GetByIdAsync(CurrentUserId.Value);
            return user == null ? NotFound() : Ok(user);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _userService.GetByIdAsync(id);
            return user == null ? NotFound() : Ok(user);
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] UserRegisterData data)
        {
            try
            {
                var result = await _userService.RegisterAsync(data);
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
            var result = await _userService.LoginAsync(data);
            return result == null
                ? Unauthorized(new { Message = "Invalid username or password" })
                : Ok(result);
        }

        [HttpPost("forgot-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordData data)
        {
            // Use the request's Origin header so the link points to whichever frontend
            // (localhost / staging / prod) initiated the reset.
            var origin = Request.Headers["Origin"].ToString();
            if (string.IsNullOrWhiteSpace(origin))
                origin = "http://localhost:5173";

            await _userService.RequestPasswordResetAsync(data.Email, origin);
            // Always return 200 so we don't leak which emails are registered.
            return Ok(new { Message = "If an account exists for that email, a reset link has been sent." });
        }

        [HttpPost("reset-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordData data)
        {
            var success = await _userService.ResetPasswordAsync(data.Token, data.NewPassword);
            return success
                ? Ok(new { Message = "Password updated. You can now sign in with the new password." })
                : BadRequest(new { Message = "This reset link is invalid or has expired." });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UserUpdateData data)
        {
            if (CurrentUserId != id && !IsAdmin)
                return Forbid();

            var updated = await _userService.UpdateAsync(id, data);
            return updated == null ? NotFound() : Ok(updated);
        }

        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordData data)
        {
            if (CurrentUserId == null) return Unauthorized();
            var success = await _userService.ChangePasswordAsync(CurrentUserId.Value, data.CurrentPassword, data.NewPassword);
            return success
                ? Ok(new { Message = "Password changed successfully" })
                : BadRequest(new { Message = "Current password is incorrect" });
        }

        [HttpDelete("me")]
        public async Task<IActionResult> DeleteMe()
        {
            if (CurrentUserId == null) return Unauthorized();
            return await _userService.DeleteAsync(CurrentUserId.Value) ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            return await _userService.DeleteAsync(id) ? NoContent() : NotFound();
        }
    }
}
