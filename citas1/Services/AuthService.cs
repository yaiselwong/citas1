namespace citas1.Services
{
    using citas1.Data.UoW;
    using citas1.Interfaces;
    using Citas1.Shared.Request;
    using Microsoft.IdentityModel.Tokens;
    using System.IdentityModel.Tokens.Jwt;
    using System.Security.Claims;
    using System.Text;
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _uow;
        private readonly IConfiguration _config;

        public AuthService(IUnitOfWork uow, IConfiguration config)
        {
            _uow = uow;
            _config = config;
        }

        public async Task<string?> LoginAdminAsync(LoginRequest request)
        {
            var admin = await _uow.AdminUsers
                .GetAsync(a => a.Username == request.Username && a.IsActive);

            if (admin == null) return null;
            if (!BCrypt.Net.BCrypt.Verify(request.Password, admin.PasswordHash))
                return null;

            return GenerateToken(admin.Username, "Admin");
        }

        public async Task<string?> LoginUserAsync(LoginRequest request)
        {
            var user = await _uow.AppUsers
                .GetAsync(u => u.Username == request.Username && u.IsActive);

            if (user == null) return null;
            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                return null;

            return GenerateToken(user.Username, "User");
        }

        private string GenerateToken(string username, string role)
        {
            var jwt = _config.GetSection("Jwt");

            var claims = new[]
            {
            new Claim(ClaimTypes.Name, username),
            new Claim(ClaimTypes.Role, role)
        };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwt["Key"]!)
            );

            var token = new JwtSecurityToken(
                issuer: jwt["Issuer"],
                audience: jwt["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    int.Parse(jwt["ExpireMinutes"]!)
                ),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
