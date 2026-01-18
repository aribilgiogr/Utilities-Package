using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Utilities.Helpers
{
    public interface IJwtHelper
    {
        string? GenerateToken(string userId, string email, int expireMinutes = 60);
    }

    public class JwtHelper(IConfiguration configuration) : IJwtHelper
    {
        public string? GenerateToken(string userId, string email, int expireMinutes = 60)
        {
            string? secretkey = configuration["JwtSettings:SecretKey"];
            if (!string.IsNullOrEmpty(secretkey))
            {
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretkey));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var claims = new[]
                {
                new Claim(JwtRegisteredClaimNames.Sub, userId),
                new Claim(JwtRegisteredClaimNames.Email, email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            };
                var token = new JwtSecurityToken(
                        issuer: configuration["JwtSettings:Issuer"],
                        audience: configuration["JwtSettings:Audience"],
                        claims: claims,
                        expires: DateTime.Now.AddMinutes(expireMinutes),
                        signingCredentials: creds
                    );

                return new JwtSecurityTokenHandler().WriteToken(token);
            }
            return null;
        }
    }
}
