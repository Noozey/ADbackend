using Backend.Application.DTOs;
using Backend.Application.Interfaces;
using Backend.Domain.Entities;

namespace Backend.Application.Services;

public class PurchaseInvoiceService(IPurchaseInvoiceRepository repo) : IPurchaseInvoiceService
{
    public async Task<PurchaseInvoiceResultDto> CreateAsync(CreatePurchaseInvoiceDto dto, string adminId)
    {
        var vendor = await repo.GetVendorByIdAsync(dto.VendorId)
            ?? throw new Exception($"Vendor {dto.VendorId} not found");

        var invoice = new PurchaseInvoice
        {
            VendorId = dto.VendorId,
            AdminId = adminId,
            PurchaseDate = DateTime.UtcNow,
        };

        var resultItems = new List<PurchaseInvoiceItemResultDto>();
        decimal total = 0;

        foreach (var item in dto.Items)
        {
            var part = await repo.GetPartByIdAsync(item.PartId)
                ?? throw new Exception($"Part {item.PartId} not found");

            var lineTotal = item.UnitPrice * item.Quantity;
            total += lineTotal;

            part.StockQuantity += item.Quantity;

            invoice.Items.Add(new PurchaseInvoiceItem
            {
                PartId = item.PartId,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                LineTotal = lineTotal,
            });

            resultItems.Add(new PurchaseInvoiceItemResultDto
            {
                PartName = part.Name,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                LineTotal = lineTotal,
            });
        }

        invoice.TotalAmount = total;
        await repo.CreateAsync(invoice);

        return new PurchaseInvoiceResultDto
        {
            PurchaseInvoiceId = invoice.PurchaseInvoiceId,
            VendorName = vendor.Name,
            PurchaseDate = invoice.PurchaseDate,
            TotalAmount = invoice.TotalAmount,
            Items = resultItems,
        };
    }

    public async Task<IEnumerable<PurchaseInvoiceResultDto>> GetAllAsync() =>
        (await repo.GetAllAsync()).Select(ToDto);

    public async Task<IEnumerable<PurchaseInvoiceResultDto>> GetByVendorAsync(int vendorId) =>
    (await repo.GetByVendorAsync(vendorId)).Select(ToDto);

    public async Task<PurchaseInvoiceResultDto?> GetByIdAsync(int id) =>
        await repo.GetByIdAsync(id) is { } p ? ToDto(p) : null;

    private static PurchaseInvoiceResultDto ToDto(PurchaseInvoice p) => new()
    {
        PurchaseInvoiceId = p.PurchaseInvoiceId,
        VendorName = p.Vendor!.Name,
        PurchaseDate = p.PurchaseDate,
        TotalAmount = p.TotalAmount,
        Items = p.Items.Select(i => new PurchaseInvoiceItemResultDto
        {
            PartName = i.Part!.Name,
            Quantity = i.Quantity,
            UnitPrice = i.UnitPrice,
            LineTotal = i.LineTotal,
        }).ToList(),
    };
}