namespace Backend.Application.DTOs.Customers;

public sealed record UpdateCustomerProfileRequest(
    int CustomerId,
    string Name,
    string Email,
    string Phone,
    string Address);
