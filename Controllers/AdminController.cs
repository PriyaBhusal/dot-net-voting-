using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VotingSystem.Data;
using VotingSystem.Models;
using BCrypt.Net;

namespace VotingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        // Create new admin (only accessible by existing admins)
        [HttpPost("create")]
        public async Task<IActionResult> CreateAdmin([FromBody] LoginRequest request)
        {
            // Check if username already exists
            if (_context.Admins.Any(a => a.Username == request.Username))
            {
                return BadRequest(new { message = "Username already exists" });
            }

            var admin = new Admin
            {
                Username = request.Username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
            };

            _context.Admins.Add(admin);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Admin created successfully" });
        }

        // Get all admins
        [HttpGet]
        public IActionResult GetAdmins()
        {
            var admins = _context.Admins.Select(a => new {
                a.Id,
                a.Username,
                a.CreatedAt,
                a.LastLogin
            }).ToList();
            
            return Ok(admins);
        }
    }
}