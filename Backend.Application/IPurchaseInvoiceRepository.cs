using Backend.Domain.Entities;

namespace Backend.Application.Interfaces;

public interface IPurchaseInvoiceRepository
{
    Task<PurchaseInvoice> CreateAsync(PurchaseInvoice invoice);
    Task<IEnumerable<PurchaseInvoice>> GetAllAsync();
    Task<PurchaseInvoice?> GetByIdAsync(int id);
    Task<Vendor?> GetVendorByIdAsync(int id);
    Task<Part?> GetPartByIdAsync(int id);
    Task SaveChangesAsync();

    Task<IEnumerable<PurchaseInvoice>> GetByVendorAsync(int vendorId);
}