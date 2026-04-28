using Backend.Domain.Enums;

namespace Backend.Application.DTOs.Staff;

public sealed record UpdateStaffRoleRequest(int StaffId, UserRole Role);
