using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LectureChatApi.Data;
using LectureChatApi.Models;

namespace LectureChatApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MessagesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MessagesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetMessages([FromQuery] string room = "Общий", [FromQuery] int limit = 100)
        {
            var messages = await _context.Messages
                .Where(m => m.ChatRoom == room)
                .OrderByDescending(m => m.SentAt)
                .Take(limit)
                .OrderBy(m => m.SentAt)
                .Select(m => new MessageResponse
                {
                    Id = m.Id,
                    UserId = m.UserId,
                    Username = m.Username,
                    Text = m.Text,
                    ChatRoom = m.ChatRoom,
                    SentAt = m.SentAt
                })
                .ToListAsync();

            return Ok(messages);
        }

        [HttpGet("rooms")]
        public async Task<IActionResult> GetRooms()
        {
            var rooms = await _context.Messages
                .Select(m => m.ChatRoom)
                .Distinct()
                .ToListAsync();

            return Ok(rooms);
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage(SendMessageRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Text))
                return BadRequest(new { error = "Текст сообщения не может быть пустым" });

            var user = await _context.Users.FindAsync(request.UserId);
            if (user == null)
                return BadRequest(new { error = "Пользователь не найден" });

            var message = new Message
            {
                UserId = request.UserId,
                Username = request.Username,
                Text = request.Text,
                ChatRoom = request.ChatRoom ?? "Общий",
                SentAt = DateTime.UtcNow
            };

            _context.Messages.Add(message);
            await _context.SaveChangesAsync();

            return Ok(new MessageResponse
            {
                Id = message.Id,
                UserId = message.UserId,
                Username = message.Username,
                Text = message.Text,
                ChatRoom = message.ChatRoom,
                SentAt = message.SentAt
            });
        }
    }
}
