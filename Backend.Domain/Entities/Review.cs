using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Domain.Entities;

public class Review
{
    [Key]
    public int Id { get; set; }
    public string CustomerId { get; set; } = string.Empty;
    [ForeignKey("CustomerId")]
    public User? Customer { get; set; }
    public int AppointmentId { get; set; }
    [ForeignKey("AppointmentId")]
    public Appointment? Appointment { get; set; }
    public string Content { get; set; } = string.Empty;
    public int? Rating { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
