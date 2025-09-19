using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace VotingSystem.Services
{
    public class TokenService
    {
        public string GenerateToken(string username)
        {
            
           // var tokenHandler = new JwtSecurityTokenHandler();
            
            // Read from environment variable directly
            var secret = Environment.GetEnvironmentVariable("VOTINGSYSTEM_JWT_SECRET") 
                ?? throw new InvalidOperationException("JWT Secret is not configured. Set VOTINGSYSTEM_JWT_SECRET environment variable.");
            
             if (string.IsNullOrEmpty(secret))
                {
                    throw new InvalidOperationException("JWT Secret is not configured");
                }
            Console.WriteLine($"TokenService Secret: {secret}");
            Console.WriteLine($"TokenService Secret length: {secret.Length}");
            Console.WriteLine("===============================");
            
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(secret);

            if (secret.Length < 32)
            {
                throw new ArgumentException($"JWT Secret must be at least 32 characters long. Current length: {secret.Length}");
            }
            
            //var key = Encoding.ASCII.GetBytes(secret);
            
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, username),
                    new Claim(ClaimTypes.Role, "Admin")
                }),
                Expires = DateTime.UtcNow.AddHours(2),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key), 
                    SecurityAlgorithms.HmacSha256Signature)
            };
            
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}