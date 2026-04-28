using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Domain.Entities;

public class Vehicle
{
    [Key]
    public int VehicleId { get; set; }

    [Required]
    public int CustomerId { get; set; }

    [ForeignKey(nameof(CustomerId))]
    public User? Customer { get; set; }

    [Required]
    public string VehicleNumber { get; set; } = string.Empty;

    public string Make { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public int Year { get; set; }

    public string? Color { get; set; }

    public string? Vin { get; set; }

    public int Mileage { get; set; }
}
