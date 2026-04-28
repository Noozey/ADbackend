namespace Backend.Application.DTOs.Vendors;

public sealed record CreateVendorRequest(
    string Name,
    string ContactPerson,
    string ContactEmail,
    string PhoneNumber,
    string Address,
    string Notes,
    bool IsActive);
