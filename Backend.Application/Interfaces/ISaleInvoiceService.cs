using Backend.Application.DTOs;

namespace Backend.Application.Interfaces;

public interface ISaleInvoiceService
{
    Task<SaleInvoiceResponseDto> CreateAsync(CreateSaleInvoiceDto dto);
    Task<SaleInvoiceResponseDto> CreateForCustomerAsync(string customerId, CreateCustomerSaleInvoiceDto dto);
    Task<List<SaleInvoiceResponseDto>> GetAllAsync();
    Task<SaleInvoiceResponseDto?> GetByIdAsync(int id);
    Task<List<SaleInvoiceResponseDto>> GetByCustomerIdAsync(string customerId);
    Task SendInvoiceEmailAsync(int invoiceId);
}
