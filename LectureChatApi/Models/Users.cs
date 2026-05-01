using System.ComponentModel.DataAnnotations;

namespace LectureChatApi.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Username { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
    }
}

