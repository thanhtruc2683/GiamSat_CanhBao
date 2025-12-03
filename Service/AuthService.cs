using GiamSat_CanhBao.Abstract;
using GiamSat_CanhBao.Data;
using GiamSat_CanhBao.DTO;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace GiamSat_CanhBao.Service
{
    public class AuthService : IAuthService
    {
        private readonly ITaikhoanRepository _userRepository;
        private readonly IConfiguration _config;
        public AuthService(ITaikhoanRepository userRepository, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _config = configuration;
        }

        public async Task<Result<string>> LoginAsync(LoginDTO loginDto)
        {
            // 1. Tìm user bằng repository
            var user = await _userRepository.GetByTenDangNhap(loginDto.Username);

            // 2. Kiểm tra user có tồn tại không
            if (user == null)
            {
                return await Result<string>.FailureResult("Sai tên đăng nhập hoặc mật khẩu.");
            }

            // 3. Kiểm tra mật khẩu (dùng BCrypt.Verify)
            if (!BCrypt.Net.BCrypt.Verify(loginDto.Password, user.MatKhauHash))
            {
                return await Result<string>.FailureResult("Sai tên đăng nhập hoặc mật khẩu.");
            }

            // 4. Nếu mật khẩu đúng -> Tạo Token
            var token = GenerateJwtToken(user);

            return await Result<string>.SuccessResult(token, "Đăng nhập thành công.");
        }

        private string GenerateJwtToken(Taikhoan user)
        {
            // Lấy thông tin từ appsettings.json (Bạn đã cấu hình ở bước trước)
            var jwtKey = _config["Jwt:Key"];
            var jwtIssuer = _config["Jwt:Issuer"];

            // Tạo 'claims' (là các thông tin bạn muốn lưu trong token)
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.TenDangNhap), // Tên user
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()), // ID duy nhất của token
                new Claim(ClaimTypes.NameIdentifier, user.MaTaiKhoan.ToString()), // ID của user
                new Claim(ClaimTypes.Role, user.VaiTro) // **Rất quan trọng cho việc phân quyền**
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: jwtIssuer,
                audience: jwtIssuer,
                claims: claims,
                expires: DateTime.Now.AddDays(1), // Thời gian sống 1 ngày
                signingCredentials: creds
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
