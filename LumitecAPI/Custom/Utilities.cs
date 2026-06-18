using LumitecAPI.Models;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace LumitecAPI.Custom
{
    public class Utilities
    {
        private readonly IConfiguration _config;
        public Utilities(IConfiguration configuration)
        {
            _config = configuration;
        }

        public String encriptarSHA256(String input)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(input));
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    sb.Append(bytes[i].ToString("x2"));
                }
                return sb.ToString();

            }
        }
        public string GenerateRefreshToken()
        {
            var randomNumber = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        public string generarJwT(Usuario usuario, Role role)
        {
            var claims = new[]
            {
        new Claim(ClaimTypes.NameIdentifier, usuario.idUser.ToString()),
        new Claim(ClaimTypes.Name, usuario.Users),
        new Claim(ClaimTypes.Role, role.Rol),
        new Claim(JwtRegisteredClaimNames.Sub, usuario.Users),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
    };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JWT:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["JWT:Issuer"],        // ← esto debe estar definido
                audience: _config["JWT:Audience"],    // ← esto también
                claims: claims,
                expires: DateTime.UtcNow.AddHours(7),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

    }
}
