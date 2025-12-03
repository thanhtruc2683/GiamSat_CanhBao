using GiamSat_CanhBao.Abstract;
using GiamSat_CanhBao.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GiamSat_CanhBao.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }
        [AllowAnonymous] // Cho phép tất cả mọi người truy cập
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO loginDto)
        {
            var result = await _authService.LoginAsync(loginDto);

            if (!result.Success)
            {
                // Trả về 401 Unauthorized (lỗi xác thực)
                return Unauthorized(result);
            }

            // Trả về 200 OK với (token)
            return Ok(result);
        }

    }
}
