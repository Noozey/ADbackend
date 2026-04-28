using System.ComponentModel.DataAnnotations;

namespace Backend.Domain.Entities;

public class Vendor
{
    [Key]
    public int VendorId { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public string? ContactPerson { get; set; }

    public string? ContactEmail { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Address { get; set; }

    public string? Notes { get; set; }

    public bool IsActive { get; set; } = true;
}
