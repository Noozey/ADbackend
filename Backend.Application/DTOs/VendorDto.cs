using System.ComponentModel.DataAnnotations;

namespace Backend.Application.DTOs;

public class VendorDto
{
    public int VendorId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ContactEmail { get; set; }
}

public class CreateVendorDto
{
    [Required]
    public string Name { get; set; } = string.Empty;
    public string? ContactEmail { get; set; }
}

public class UpdateVendorDto
{
    [Required]
    public string Name { get; set; } = string.Empty;
    public string? ContactEmail { get; set; }
}