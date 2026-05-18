namespace Backend.Application.DTOs;

public class CustomerHistoryDto
{
    public List<SaleInvoiceResponseDto> PurchaseHistory { get; set; } = new();
    public List<AppointmentDto> ServiceHistory { get; set; } = new();
}

public class CustomerOverviewDto
{
    public string CustomerId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public List<VehicleDto> Vehicles { get; set; } = new();
    public CustomerHistoryDto History { get; set; } = new();
}
