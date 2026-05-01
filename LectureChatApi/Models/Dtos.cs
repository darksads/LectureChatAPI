namespace LectureChatApi.Models
{
    public class LoginRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class RegisterRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class LoginResponse
    {
        public int UserId { get; set; }
        public string Username { get; set; }
    }

    public class SendMessageRequest
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Text { get; set; }
        public string ChatRoom { get; set; }
    }

    public class MessageResponse
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Text { get; set; }
        public string ChatRoom { get; set; }
        public DateTime SentAt { get; set; }
    }
}
