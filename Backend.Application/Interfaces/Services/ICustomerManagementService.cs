using Backend.Application.DTOs.Customers;

namespace Backend.Application.Interfaces.Services;

public interface ICustomerManagementService
{
    Task<CustomerResponse> RegisterCustomerByStaffAsync(
        RegisterCustomerByStaffRequest request,
        CancellationToken cancellationToken = default);

    Task<CustomerResponse> SelfRegisterAsync(
        SelfRegisterCustomerRequest request,
        CancellationToken cancellationToken = default);

    Task<CustomerResponse> UpdateCustomerProfileAsync(
        UpdateCustomerProfileRequest request,
        CancellationToken cancellationToken = default);

    Task<CustomerResponse> AddVehicleAsync(
        int customerId,
        AddVehicleRequest request,
        CancellationToken cancellationToken = default);

    Task<CustomerResponse> UpdateVehicleAsync(
        int customerId,
        UpdateVehicleRequest request,
        CancellationToken cancellationToken = default);

    Task<CustomerResponse> RemoveVehicleAsync(
        int customerId,
        int vehicleId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<CustomerResponse>> GetAllCustomersAsync(CancellationToken cancellationToken = default);

    Task<CustomerResponse> GetCustomerByIdAsync(int customerId, CancellationToken cancellationToken = default);
}
