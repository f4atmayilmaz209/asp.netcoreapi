using ContactlistAPI.Models.Auth;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ContactlistAPI.Services
{
    public class TokenService
    {
        private readonly JwtSettings _jwt;
        public TokenService(IOptions<JwtSettings> jwt)
        {
            _jwt = jwt.Value;
        }
        public string GenerateToken(int userId,string email)
        {
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub,email),
                new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString()),
                new Claim("UserId",userId.ToString()),
                new Claim(ClaimTypes.Email,email)
            };
            var key = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(_jwt.Key));
            var creds = new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256);

            var token=new JwtSecurityToken(
                issuer:_jwt.Issuer,
                audience:_jwt.Audience,
                claims:claims,
                expires:DateTime.UtcNow.AddMinutes(_jwt.ExpiryMinutes),
                signingCredentials: creds);
            return new JwtSecurityTokenHandler().WriteToken(token);

        }
    }
}
