using Backend.Domain.Enums;

namespace Backend.Application.DTOs.Staff;

public sealed record RegisterStaffRequest(
    string Name,
    string Email,
    string Phone,
    string Password,
    string JobTitle,
    UserRole Role);
