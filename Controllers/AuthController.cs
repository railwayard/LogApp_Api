using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using LogApp.Api.Data;
using LogApp.Api.Models.DTOs;
using LogApp.Api.Models.Identity;
using LogApp.Api.Services.Interfaces;

namespace LogApp.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IJwtService _jwt;

        public AuthController(AppDbContext db, IJwtService jwt)
        {
            _db = db;
            _jwt = jwt;
        }

        // ✅ REGISTER
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (await _db.Users.AnyAsync(u => u.Username == request.Username))
                return BadRequest("User already exists");

            var role = await _db.Roles.FirstOrDefaultAsync(r => r.Name == "User");
            if (role == null)
                return StatusCode(500, "Default role not found");

            using var hmac = new HMACSHA256();
            var passwordHash = Convert.ToBase64String(
                hmac.ComputeHash(Encoding.UTF8.GetBytes(request.Password))
            );

            var user = new User
            {
                Username = request.Username,
                PasswordHash = passwordHash,
                RoleId = role.Id,
                Role = role,
                CreatedAt = DateTime.UtcNow
            };


            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            return Ok("User registered successfully");
        }

        // ✅ LOGIN
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await _db.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Username == request.Username);

            if (user == null)
                return Unauthorized("Invalid credentials");

            var token = _jwt.GenerateToken(user);

            return Ok(new
            {
                token,
                role = user.Role.Name
            });
        }
    }
}





