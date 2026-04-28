using Backend.Application.DTOs.Vendors;

namespace Backend.Application.Interfaces.Services;

public interface IVendorManagementService
{
    Task<VendorResponse> CreateVendorAsync(CreateVendorRequest request, CancellationToken cancellationToken = default);

    Task<VendorResponse> UpdateVendorAsync(UpdateVendorRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<VendorResponse>> GetAllVendorsAsync(CancellationToken cancellationToken = default);

    Task<VendorResponse> GetVendorByIdAsync(int vendorId, CancellationToken cancellationToken = default);

    Task DeleteVendorAsync(int vendorId, CancellationToken cancellationToken = default);
}
