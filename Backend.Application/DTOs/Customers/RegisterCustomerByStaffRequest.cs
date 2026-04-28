namespace Backend.Application.DTOs.Customers;

public sealed record RegisterCustomerByStaffRequest(
    int StaffId,
    string Name,
    string Email,
    string Phone,
    string Address,
    IReadOnlyCollection<AddVehicleRequest> Vehicles);
