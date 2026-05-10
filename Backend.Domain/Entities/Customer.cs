using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Domain.Entities;

public class Customer
{
    [Key]
    public int Id { get; set; }

    [NotMapped]
    public int CustomerId
    {
        get => Id;
        set => Id = value;
    }

    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string? Address { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [NotMapped]
    public DateTime RegisteredAt
    {
        get => CreatedAt;
        set => CreatedAt = value;
    }

    // Navigation properties
    public List<Vehicle> Vehicles { get; set; } = new();
    public List<ServiceRecord> ServiceRecords { get; set; } = new();
}

public class ServiceRecord
{
    [Key]
    public int Id { get; set; }

    public int CustomerId { get; set; }

    [ForeignKey(nameof(CustomerId))]
    public Customer? Customer { get; set; }

    public int VehicleId { get; set; }

    [ForeignKey(nameof(VehicleId))]
    public Vehicle? Vehicle { get; set; }

    public string Description { get; set; } = string.Empty;
    public DateTime ServiceDate { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Cost { get; set; }

    public string? PartsUsed { get; set; }
}
