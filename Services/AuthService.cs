using VotingSystem.Models;
using VotingSystem.Data;
using BCrypt.Net;

namespace VotingSystem.Services
{
    public class AuthService
    {
        private readonly AppDbContext _context;
        private readonly TokenService _tokenService;

        public AuthService(AppDbContext context, TokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }

        public async Task<AuthResponse?> Authenticate(LoginRequest request)
        {
            var admin = _context.Admins.FirstOrDefault(a => a.Username == request.Username);
            
            if (admin == null || !BCrypt.Net.BCrypt.Verify(request.Password, admin.PasswordHash))
            {
                return null;
            }

            // Update last login
            admin.LastLogin = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var token = _tokenService.GenerateToken(admin.Username);
            
            return new AuthResponse
            {
                Token = token,
                Expiration = DateTime.UtcNow.AddHours(2),
                Username = admin.Username
            };
        }
    }
}