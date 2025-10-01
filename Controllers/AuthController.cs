
using Microsoft.AspNetCore.Mvc;
using GiftOfGivers.Api.Services;
using GiftOfGivers.Api.Data;
using GiftOfGivers.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GiftOfGivers.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _auth;
        private readonly AppDbContext _db;

        public AuthController(AuthService auth, AppDbContext db)
        {
            _auth = auth;
            _db = db;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var role = await _db.Roles.FirstOrDefaultAsync(r => r.Name.ToLower() == dto.Role.ToLower());
            if (role == null) return BadRequest("Invalid role");
            var user = await _auth.RegisterAsync(dto.FirstName, dto.LastName, dto.Email, dto.Password, role.RoleID);
            if (user == null) return BadRequest("Email already exists");
            return Ok(new { user.UserID, user.Email });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var token = await _auth.LoginAsync(dto.Email, dto.Password);
            if (token == null) return Unauthorized();
            return Ok(new { token });
        }
    }

    public record RegisterDto(string FirstName, string LastName, string Email, string Password, string Role);
    public record LoginDto(string Email, string Password);
}
