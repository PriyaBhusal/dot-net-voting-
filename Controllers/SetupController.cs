using Microsoft.AspNetCore.Mvc;
using VotingSystem.Services;

namespace VotingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SetupController : ControllerBase
    {
        private readonly SetupService _setupService;

        public SetupController(SetupService setupService)
        {
            _setupService = setupService;
        }

        [HttpGet("status")]
        public async Task<IActionResult> GetSetupStatus()
        {
            var requiresSetup = await _setupService.IsFirstTimeSetupRequired();
            return Ok(new { requiresSetup });
        }

        [HttpPost("admin")]
        public async Task<IActionResult> CreateInitialAdmin([FromBody] SetupRequest request)
        {
            if (string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password) || string.IsNullOrEmpty(request.SetupToken))
            {
                return BadRequest(new { message = "Username, password, and setup token are required" });
            }

            if (request.Password.Length < 8)
            {
                return BadRequest(new { message = "Password must be at least 8 characters long" });
            }

            var result = await _setupService.CreateInitialAdmin(request.Username, request.Password, request.SetupToken);
            
            if (!result)
            {
                return BadRequest(new { message = "Setup failed. Invalid token or admin already exists." });
            }

            return Ok(new { message = "Admin created successfully" });
        }
    }

    public class SetupRequest
    {
        public required string Username { get; set; }
        public required string Password { get; set; }
        public required string SetupToken { get; set; }
    }
}