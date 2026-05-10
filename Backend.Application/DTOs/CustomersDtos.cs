namespace backend.DTOs;

public class CustomerDetailDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string? Address { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<VehicleDto> Vehicles { get; set; } = new();
    public List<ServiceRecordDto> ServiceHistory { get; set; } = new();
}

public class VehicleDto
{
    public int Id { get; set; }
    public string VehicleNumber { get; set; } = string.Empty;
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int? Year { get; set; }
    public string? Color { get; set; }
}

public class CustomerSearchResultDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public List<string> VehicleNumbers { get; set; } = new();
}

public class ServiceRecordDto
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime ServiceDate { get; set; }
    public decimal Cost { get; set; }
    public string? PartsUsed { get; set; }
    public string VehicleNumber { get; set; } = string.Empty;
}
