using Backend.Application.Interfaces;
using Backend.Domain.Entities;
using Backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Backend.Infrastructure.Repositories;

public class VendorRepository(AppDbContext db) : IVendorRepository
{
    public async Task<IEnumerable<Vendor>> GetAllAsync() =>
        await db.Vendors.ToListAsync();

    public async Task<Vendor?> GetByIdAsync(int id) =>
        await db.Vendors.FindAsync(id);

    public async Task<Vendor> CreateAsync(Vendor vendor)
    {
        db.Vendors.Add(vendor);
        await db.SaveChangesAsync();
        return vendor;
    }

    public async Task<Vendor?> UpdateAsync(int id, Vendor vendor)
    {
        var existing = await db.Vendors.FindAsync(id);
        if (existing is null) return null;
        existing.Name = vendor.Name;
        existing.ContactEmail = vendor.ContactEmail;
        await db.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await db.Vendors.FindAsync(id);
        if (existing is null) return false;
        db.Vendors.Remove(existing);
        await db.SaveChangesAsync();
        return true;
    }
}