namespace Backend.Application.DTOs.Customers;

public sealed record SelfRegisterCustomerRequest(
    string Name,
    string Email,
    string Phone,
    string Address,
    string Password,
    IReadOnlyCollection<AddVehicleRequest> Vehicles);
