using VotingSystem.Models;
using BCrypt.Net;
using Microsoft.EntityFrameworkCore;

namespace VotingSystem.Data
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context, IConfiguration configuration)
        {
            context.Database.EnsureCreated();

            // Check if admin already exists
            if (!context.Admins.Any())
            {
                // No longer creating admin here - will be done through secure setup process
                Console.WriteLine("No admin found. Please use the setup endpoint to create the first admin.");
                
                // Optional: You can also log this to proper logging system
                var logger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger("DbInitializer");
                logger.LogInformation("No admin accounts found. Please use the /api/setup/admin endpoint to create the first admin.");
            }
            else
            {
                Console.WriteLine("Database already initialized with admin accounts.");
            }
        }
    }
}