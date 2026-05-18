namespace Backend.Application.DTOs;

public class CreateVehicleDto
{
    public string VehicleNumber { get; set; } = string.Empty;
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Mileage { get; set; }
}

public class VehicleResponseDto
{
    public int VehicleId { get; set; }
    public string VehicleNumber { get; set; } = string.Empty;
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Mileage { get; set; }
}

public class BookAppointmentDto
{
    public int VehicleId { get; set; }
    public DateTime AppointmentDate { get; set; }
    public string? Description { get; set; }
}

public class AppointmentResponseDto
{
    public int AppointmentId { get; set; }
    public string CustomerId { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public int VehicleId { get; set; }
    public string VehicleNumber { get; set; } = string.Empty;
    public string AppointmentDate { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Status { get; set; } = string.Empty;
    public string CreatedAt { get; set; } = string.Empty;
}

public class UpdateAppointmentStatusDto
{
    public string Status { get; set; } = string.Empty;
}

public class CreateReviewDto
{
    public int AppointmentId { get; set; }
    public string Content { get; set; } = string.Empty;
    public int? Rating { get; set; }
}

public class ReviewResponseDto
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int AppointmentId { get; set; }
    public string Content { get; set; } = string.Empty;
    public int? Rating { get; set; }
    public string CreatedAt { get; set; } = string.Empty;
}

public class SubmitPartRequestDto
{
    public string PartName { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class PartRequestResponseDto
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string PartName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Status { get; set; } = string.Empty;
    public string CreatedAt { get; set; } = string.Empty;
}

public class UpdatePartRequestStatusDto
{
    public string Status { get; set; } = string.Empty;
}
