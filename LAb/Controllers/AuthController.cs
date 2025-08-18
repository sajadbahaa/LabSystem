using LAB_Buisness.Auth.Model;
using LAB_Buisness.DTOs;
using LAB_Buisness.DTOs.Auth;
using LAB_Buisness.Exceptions;
using LAB_Buisness.Interfaces;
using LAB_Buisness.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LAb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthRepository _authRepository;
        public AuthController(IAuthRepository authRepository)
        {
            _authRepository = authRepository;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterModel model)
        {
            var result = await _authRepository.RegisterAsync(model);
            if (!result.IsAuthenticated)
            {
                return BadRequest(result.Message);
            }
            return Ok(new { result.UserName, result.UserId, result.Roles, result.Token, result.RefreshToken, result.RefreshTokenExpiresOn});
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] TokenRequestModel model)
        {
            var result = await _authRepository.LoginAsync(model);
            return !result.IsAuthenticated

             ? Unauthorized(ApiEnvelope<object>.Fail(result.Message, 401, ctx: HttpContext))

             : Ok(ApiEnvelope<AuthModel>.Ok(result, result.Message,ctx:HttpContext));
        }

        [HttpPost("addRole")]
        public async Task<IActionResult> AddRole([FromBody] RoleModel model)
        {
            var result = await _authRepository.AddRoleAsync(model);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(model);
        }

        [HttpGet("GetAllUsers")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _authRepository.GetAllUsersAsync();
            return Ok(ApiEnvelope<IEnumerable<UserDto>>.Ok(users,"تم بنجاح" , ctx: HttpContext));
        }

        [HttpGet("GetBy{username}")]
        public async Task<IActionResult> GetUserDetails(string username)
        {
            if (string.IsNullOrEmpty(username))
                return BadRequest("username is required.");

            var user = await _authRepository.GetUserDetailsAsync(username);
            return user is null ?
                NotFound(ApiEnvelope<UserDto>.Fail(" user not found",404,ctx:HttpContext))
                : Ok(ApiEnvelope<UserDto>.Ok(user,"تم بنجاح",ctx: HttpContext));
        }

        [HttpDelete("Delete{username}")]
        public async Task<IActionResult> DeleteUser(string username)
        {
            if (string.IsNullOrEmpty(username))
                return BadRequest("username is required.");
            var result = await _authRepository.DeleteUserAsync(username);
            return !result.Success
                ? BadRequest(result.Message)
            : Ok(result.Message);
        }

        [HttpPost("changePassword")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordModel model)
        {
            var result = await _authRepository.ChangePasswordAsync(model);
            if (!result.Success)
                return BadRequest(result.Message);
            return Ok(result.Message);
        }

        [HttpPost("resetPassword")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordModel model)
        {
            var result = await _authRepository.ResetPasswordAsync(model);
            if (!result.Success)
                return BadRequest(result.Message);
            return Ok(result.Message);
        }

        // قفل مستخدم
        [HttpPost("lockBy{userId}")]
        public async Task<IActionResult> LockUser(string userId)
        {
            if (string.IsNullOrEmpty(userId))
                return BadRequest("UserId is required.");

            var result = await _authRepository.LockUserAsync(userId);
            return !result.Success
                ? BadRequest(ApiEnvelope<OperationResult>.Fail(result.Message, 404, ctx: HttpContext))
            : Ok(ApiEnvelope<OperationResult>.Ok(result, ctx: HttpContext));
        }

        // فك قفل مستخدم
        [HttpPost("unlockBy{userId}")]
        public async Task<IActionResult> UnlockUser(string userId)
        {
            if (string.IsNullOrEmpty(userId))
                return BadRequest("UserId is required.");

            var result = await _authRepository.UnlockUserAsync(userId);
           return  !result.Success
                ? BadRequest(ApiEnvelope<OperationResult>.Fail(result.Message,404,ctx: HttpContext))
            : Ok(ApiEnvelope<OperationResult>.Ok(result,ctx:HttpContext));
        }

        [HttpPost("removeRole")]
        public async Task<IActionResult> RemoveRole([FromBody] RoleModel model)
        {
            var result = await _authRepository.RemoveRoleAsync(model);
            if (!result.Success)
                return BadRequest(result.Message);
            return Ok(result.Message);
        }

        [HttpGet("existsBy/{username}")]
        public async Task<IActionResult> IsUserExists(string username)
        {
            if (string.IsNullOrEmpty(username))
                return BadRequest("username is required.");

            var exists = await _authRepository.IsUserExistsAsync(username);
            return Ok(exists);
        }

        [HttpPost("refreshToken")]
        public async Task<IActionResult> RefreshToken([FromBody] string refreshToken)
        {
            if (string.IsNullOrEmpty(refreshToken))
                return BadRequest("يرجى تزويد التوكن.");

            var result = await _authRepository.RefreshTokenAsync(refreshToken);

            if (!result.IsAuthenticated)
                return BadRequest(result.Message);

            return Ok(result);
        }

    }
}
