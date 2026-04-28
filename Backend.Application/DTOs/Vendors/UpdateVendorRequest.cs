namespace Backend.Application.DTOs.Vendors;

public sealed record UpdateVendorRequest(
    int VendorId,
    string Name,
    string ContactPerson,
    string ContactEmail,
    string PhoneNumber,
    string Address,
    string Notes,
    bool IsActive);
