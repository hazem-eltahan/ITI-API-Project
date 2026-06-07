using ECommerceAPI.BLL;
using ECommerceAPI.Common;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceAPI.APIs.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthManager _authManager;

        public AuthController(IAuthManager authManager)
        {
            _authManager = authManager;
        }

        [HttpPost("register")]
        public async Task<ActionResult<GeneralResult>> Register([FromBody] RegisterDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(GeneralResult.Fail("Invalid input."));

            var result = await _authManager.RegisterAsync(dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("login")]
        public async Task<ActionResult<GeneralResult<TokenDto>>> Login([FromBody] LoginDto dto)
        {
            var result = await _authManager.LoginAsync(dto);
            return result.Success ? Ok(result) : Unauthorized(result);
        }
    }
}
