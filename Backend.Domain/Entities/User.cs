using System.ComponentModel.DataAnnotations;

namespace Backend.Domain.Entities
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = "Customer";
        public string? Phone { get; set; }
        public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
    }
}
