using LAB_Buisness.Auth;
using LAB_Buisness.Auth.Model;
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
            return Ok(new { result.UserName, result.UserId, result.Roles, result.Token, result.ExpiresOn});
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] TokenRequestModel model)
        {
            var result = await _authRepository.LoginAsync(model);
            if (!result.IsAuthenticated)
            {
                return Unauthorized(result.Message);
            }
            return Ok(new { result.UserName, result.UserId, result.Roles, result.Token, result.ExpiresOn });
        }
    }
}
