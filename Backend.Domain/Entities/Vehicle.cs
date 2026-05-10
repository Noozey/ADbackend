using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Domain.Entities;

public class Vehicle
{
    [Key]
    public int Id { get; set; }

    [NotMapped]
    public int VehicleId
    {
        get => Id;
        set => Id = value;
    }

    public int CustomerId { get; set; }

    [ForeignKey(nameof(CustomerId))]
    public Customer? Customer { get; set; }

    public string VehicleNumber { get; set; } = string.Empty;
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int? Year { get; set; }
    public string? Color { get; set; }

    [NotMapped]
    public int Mileage
    {
        get => 0;
        set { }
    }
}
