using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Domain.Entities;

public class PartRequest
{
    [Key]
    public int Id { get; set; }
    public string CustomerId { get; set; } = string.Empty;
    [ForeignKey("CustomerId")]
    public User? Customer { get; set; }
    public string PartName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
