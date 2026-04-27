using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Domain.Entities
{
    public class ReviewRequest
    {
        [Key]
        public int Id { get; set; }
        public int CustomerId { get; set; }
        [ForeignKey("CustomerId")]
        public User? Customer { get; set; }

        public string Type { get; set; } = "Review"; // Review or PartRequest
        public string Content { get; set; } = string.Empty;
        public int? Rating { get; set; } // Nullable if it's a part request
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
