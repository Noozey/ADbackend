using Backend.Application.Interfaces;
using Backend.Domain.Entities;
using Backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Backend.Infrastructure.Repositories;

public class PurchaseInvoiceRepository(AppDbContext db) : IPurchaseInvoiceRepository
{
    public async Task<PurchaseInvoice> CreateAsync(PurchaseInvoice invoice)
    {
        db.PurchaseInvoices.Add(invoice);
        await db.SaveChangesAsync();
        return invoice;
    }

    public async Task<IEnumerable<PurchaseInvoice>> GetAllAsync() =>
        await db.PurchaseInvoices
            .Include(p => p.Vendor)
            .Include(p => p.Items).ThenInclude(i => i.Part)
            .ToListAsync();

    public async Task<PurchaseInvoice?> GetByIdAsync(int id) =>
        await db.PurchaseInvoices
            .Include(p => p.Vendor)
            .Include(p => p.Items).ThenInclude(i => i.Part)
            .FirstOrDefaultAsync(p => p.PurchaseInvoiceId == id);

    public async Task<IEnumerable<PurchaseInvoice>> GetByVendorAsync(int vendorId) =>
        await db.PurchaseInvoices
            .Include(p => p.Vendor)
            .Include(p => p.Items).ThenInclude(i => i.Part)
            .Where(p => p.VendorId == vendorId)
            .ToListAsync();

    public async Task<Vendor?> GetVendorByIdAsync(int id) =>
        await db.Vendors.FindAsync(id);

    public async Task<Part?> GetPartByIdAsync(int id) =>
        await db.Parts.FindAsync(id);

    public async Task SaveChangesAsync() =>
        await db.SaveChangesAsync();
}