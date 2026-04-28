using Backend.Domain.Enums;

namespace Backend.Application.DTOs.Customers;

public sealed record CustomerResponse(
    int UserId,
    string Name,
    string Email,
    string? Phone,
    string? Address,
    RegistrationSource RegistrationSource,
    int? RegisteredByStaffId,
    bool HasPortalAccess,
    DateTime RegisteredAt,
    IReadOnlyCollection<VehicleResponse> Vehicles);
