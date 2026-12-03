
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using EduTrack.ADONET.API.Configuration;
using EduTrack.ADONET.API.Interfaces.Services;
using EduTrack.ADONET.API.Models;
using Microsoft.IdentityModel.Tokens;

namespace EduTrack.ADONET.API.Services
{
    public class JwtService : IJwtService
    {
        private readonly JwtSettings _jwtSettings;

        public JwtService(JwtSettings jwtSettings)
        {
            _jwtSettings = jwtSettings;
        }

        public string GenerateToken(User user)
        {
            // 1. Create user claims
            var claims = new[]
            {
                new Claim(
                    JwtRegisteredClaimNames.Sub,
                    user.UserId.ToString()),

                new Claim("name", user.Name),

                new Claim("role", user.Designation),

                new Claim(
                    JwtRegisteredClaimNames.Jti,
                    Guid.NewGuid().ToString())
            };

            // 2. Retrieve the secret signing key
            var key = new SymmetricSecurityKey(
                Convert.FromBase64String(
                    _jwtSettings.Key));

            // 3. Define the signing algorithm
            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            // 4. Get current UTC time
            var now = DateTime.UtcNow;

            // 5. Create the JWT token
            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                notBefore: now,
                expires: now.AddMinutes(
                    _jwtSettings.ExpiryMinutes),
                signingCredentials: credentials
            );

            // 6. Convert token into a string
            return new JwtSecurityTokenHandler()
                .WriteToken(token);
        }
    }
}
