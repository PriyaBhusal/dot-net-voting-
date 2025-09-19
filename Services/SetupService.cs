using VotingSystem.Models;
using VotingSystem.Data;
using BCrypt.Net;
using Microsoft.EntityFrameworkCore;

namespace VotingSystem.Services
{
    public class SetupService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public SetupService(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<bool> IsFirstTimeSetupRequired()
        {
            return !await _context.Admins.AnyAsync();
        }

        public async Task<bool> CreateInitialAdmin(string username, string password, string setupToken)
        {
            // DEBUG: Print what we're comparing
            Console.WriteLine($"DEBUG: Received token: '{setupToken}'");
            
            // Read from environment variable directly
            var expectedToken = Environment.GetEnvironmentVariable("VOTINGSYSTEM_SETUP_TOKEN");
            Console.WriteLine($"DEBUG: Expected token from env: '{expectedToken}'");
            
            // Also check configuration as fallback
            var configToken = _configuration["Setup:Token"];
            Console.WriteLine($"DEBUG: Expected token from config: '{configToken}'");

            // Check if tokens match
            if (string.IsNullOrEmpty(expectedToken) || setupToken != expectedToken)
            {
                Console.WriteLine("DEBUG: Token validation failed!");
                return false;
            }

            // Check if admin already exists
            if (await _context.Admins.AnyAsync())
            {
                Console.WriteLine("DEBUG: Admin already exists!");
                return false;
            }

            // Create admin
            var admin = new Admin
            {
                Username = username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password)
            };

            _context.Admins.Add(admin);
            await _context.SaveChangesAsync();

            Console.WriteLine("DEBUG: Admin created successfully!");
            return true;
        }
    }
}