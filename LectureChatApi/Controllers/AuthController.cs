using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using LectureChatApi.Data;
using LectureChatApi.Models;

namespace LectureChatApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
                return BadRequest(new { error = "Логин и пароль не могут быть пустыми" });

            if (await _context.Users.AnyAsync(u => u.Username == request.Username))
                return BadRequest(new { error = "Пользователь с таким именем уже существует" });

            if (request.Password.Length < 3)
                return BadRequest(new { error = "Пароль должен быть не менее 3 символов" });

            var user = new User
            {
                Username = request.Username,
                PasswordHash = HashPassword(request.Password),
                RegisteredAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new LoginResponse { UserId = user.Id, Username = user.Username });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == request.Username);

            if (user == null || user.PasswordHash != HashPassword(request.Password))
                return Unauthorized(new { error = "Неверный логин или пароль" });

            return Ok(new LoginResponse { UserId = user.Id, Username = user.Username });
        }
    }
}
