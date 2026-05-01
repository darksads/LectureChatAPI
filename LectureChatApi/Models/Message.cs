using System.ComponentModel.DataAnnotations;

namespace LectureChatApi.Models
{
    public class Message
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Username { get; set; }

        [Required]
        public string Text { get; set; }

        [MaxLength(50)]
        public string ChatRoom { get; set; } = "Общий";

        public DateTime SentAt { get; set; } = DateTime.UtcNow;
    }
}
