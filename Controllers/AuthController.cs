using JWTDemo.Data;
using JWTDemo.DTO;
using JWTDemo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JWTDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : Controller
    {
        private readonly AppDbContext _db;
        private readonly TokenService _tokenService;

        // Dependency Injection
        // Inject AppDbContext and TokenService
        public AuthController(AppDbContext db, TokenService tokenService)
        {
            _db = db;
            _tokenService = tokenService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(UserDto dto)
        {
            var exists = await _db.Users.AnyAsync(u => u.Email == dto.Email); //john@mailinator.com

            if (exists)
                return BadRequest("User already exists");

            //john@mailinator.com
            // Manually mapping DTO to Entity
            var user = new User
            {
                Email = dto.Email, // Manually I am mapping my DTO properties with DB properties
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            return Ok("Registered");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _db.Users.FirstOrDefaultAsync(x => x.Email == dto.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return Unauthorized("Invalid credentials");

            var token = _tokenService.GenerateJwtToken(user); // john@mailinator.com,John@123

            return Ok(new { token });
        }

        // Simple in-memory blacklist
        //public static List<string> BlacklistedTokens = new();

        //[Authorize]
        //[ValidateAntiForgeryToken]
        //[HttpPost("logout")]
        //public IActionResult Logout()
        //{
        //    var token = HttpContext.Request.Headers["Authorization"]
        //                .ToString()
        //                .Replace("Bearer ", "");

        //    BlacklistedTokens.Add(token);

        //    return Ok("Logged out");
        //}
    }
}
