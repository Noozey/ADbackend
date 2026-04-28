using Backend.Domain.Enums;

namespace Backend.Application.DTOs.Staff;

public sealed record StaffResponse(
    int UserId,
    string Name,
    string Email,
    string? Phone,
    string? JobTitle,
    UserRole Role,
    bool IsActive,
    DateTime RegisteredAt);
