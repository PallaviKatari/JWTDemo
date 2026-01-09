using JWTDemo.Data;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace JWTDemo.Services
{
    public class TokenService
    {
        //Access the environments
        private readonly IConfiguration _config;

        // Dependency Injection
        public TokenService(IConfiguration config)
        {
            _config = config;
        }

        // 1, john@mailinator.com , John@123
        // Generate JWT Token
        // Create a method to generate JWT Token for a given user
        // https://www.geeksforgeeks.org/web-tech/json-web-token-jwt/
        public string GenerateJwtToken(User user)
        {
            // Access environment variables for JWT configuration
            var jwtKey = Environment.GetEnvironmentVariable("JWT_KEY")!;
            var jwtIssuer = Environment.GetEnvironmentVariable("JWT_ISSUER")!;
            var jwtAudience = Environment.GetEnvironmentVariable("JWT_AUDIENCE")!;

            // Create security key and signing credentials
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()), // 1
new Claim(JwtRegisteredClaimNames.Email, user.Email) // john@mailinator.com
};

            var token = new JwtSecurityToken(
            issuer: jwtIssuer,
            audience: jwtAudience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: creds
            );


            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
