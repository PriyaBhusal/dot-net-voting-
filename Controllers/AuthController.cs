using Microsoft.AspNetCore.Mvc;
using VotingSystem.Models;
using VotingSystem.Services;

namespace VotingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var response = await _authService.Authenticate(request);
            
            if (response == null)
                return BadRequest(new { message = "Username or password is incorrect" });
                
            return Ok(response);
        }
    }
}