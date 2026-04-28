using Backend.Application.Interfaces.Persistence;
using Backend.Domain.Entities;
using Backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Backend.Infrastructure.Repositories;

public sealed class VendorRepository : IVendorRepository
{
    private readonly AppDbContext dbContext;

    public VendorRepository(AppDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<IReadOnlyCollection<Vendor>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Vendors
            .AsNoTracking()
            .OrderBy(vendor => vendor.Name)
            .ToListAsync(cancellationToken);

    public Task<Vendor?> GetByIdAsync(int vendorId, CancellationToken cancellationToken = default) =>
        dbContext.Vendors.FirstOrDefaultAsync(vendor => vendor.VendorId == vendorId, cancellationToken);

    public async Task AddAsync(Vendor vendor, CancellationToken cancellationToken = default)
    {
        await dbContext.Vendors.AddAsync(vendor, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Vendor vendor, CancellationToken cancellationToken = default)
    {
        dbContext.Vendors.Update(vendor);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Vendor vendor, CancellationToken cancellationToken = default)
    {
        dbContext.Vendors.Remove(vendor);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
