using Backend.Application.DTOs.Staff;

namespace Backend.Application.Interfaces.Services;

public interface IStaffManagementService
{
    Task<StaffResponse> RegisterStaffAsync(RegisterStaffRequest request, CancellationToken cancellationToken = default);

    Task<StaffResponse> UpdateStaffRoleAsync(UpdateStaffRoleRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<StaffResponse>> GetAllStaffAsync(CancellationToken cancellationToken = default);

    Task<StaffResponse> GetStaffByIdAsync(int staffId, CancellationToken cancellationToken = default);
}
