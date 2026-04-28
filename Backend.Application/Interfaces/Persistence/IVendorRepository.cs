using Backend.Domain.Entities;

namespace Backend.Application.Interfaces.Persistence;

public interface IVendorRepository
{
    Task<IReadOnlyCollection<Vendor>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Vendor?> GetByIdAsync(int vendorId, CancellationToken cancellationToken = default);

    Task AddAsync(Vendor vendor, CancellationToken cancellationToken = default);

    Task UpdateAsync(Vendor vendor, CancellationToken cancellationToken = default);

    Task DeleteAsync(Vendor vendor, CancellationToken cancellationToken = default);
}
