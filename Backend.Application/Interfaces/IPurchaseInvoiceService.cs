using Backend.Application.DTOs;

namespace Backend.Application.Interfaces;

public interface IPurchaseInvoiceService
{
    Task<PurchaseInvoiceResultDto> CreateAsync(CreatePurchaseInvoiceDto dto, string adminId);
    Task<IEnumerable<PurchaseInvoiceResultDto>> GetAllAsync();
    Task<PurchaseInvoiceResultDto?> GetByIdAsync(int id);
    Task<IEnumerable<PurchaseInvoiceResultDto>> GetByVendorAsync(int vendorId);
}