using Backend.Domain.Entities;

namespace Backend.Application.Interfaces;

public interface ISalesInvoiceRepository : IRepositoryBase<SalesInvoice>
{
    Task<SalesInvoice> CreateInvoiceAsync(SalesInvoice invoice, List<(SalesItem Item, Part Part)> items);
    Task<List<SalesInvoice>> GetAllWithDetailsAsync();
    Task<SalesInvoice?> GetByIdWithDetailsAsync(int id);
    Task<List<SalesInvoice>> GetByCustomerIdWithDetailsAsync(string customerId);
}
