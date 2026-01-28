using citas1.Interfaces;
using Citas1.Shared.Request;
using Microsoft.AspNetCore.Mvc;

namespace citas1.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;

        public AuthController(IAuthService auth)
        {
            _auth = auth;
        }

        [HttpPost("admin/login")]
        public async Task<IActionResult> AdminLogin(LoginRequest request)
        {
            var token = await _auth.LoginAdminAsync(request);
            if (token == null) return Unauthorized();

            return Ok(new { token });
        }

        [HttpPost("user/login")]
        public async Task<IActionResult> UserLogin(LoginRequest request)
        {
            var token = await _auth.LoginUserAsync(request);
            if (token == null) return Unauthorized();

            return Ok(new { token });
        }
    }
}
