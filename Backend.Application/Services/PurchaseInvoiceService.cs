using Backend.Application.DTOs;
using Backend.Application.Interfaces;
using Backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Backend.Application.Services;

public class PurchaseInvoiceService(AppDbContext db) : IPurchaseInvoiceService
{
    public async Task<PurchaseInvoiceResultDto> CreateAsync(CreatePurchaseInvoiceDto dto, string adminId)
    {
        var vendor = await db.Vendors.FindAsync(dto.VendorId)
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
            var part = await db.Parts.FindAsync(item.PartId)
                ?? throw new Exception($"Part {item.PartId} not found");

            var lineTotal = item.UnitPrice * item.Quantity;
            total += lineTotal;

            // Increase stock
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
        db.PurchaseInvoices.Add(invoice);
        await db.SaveChangesAsync();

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
        await db.PurchaseInvoices
            .Include(p => p.Vendor)
            .Include(p => p.Items).ThenInclude(i => i.Part)
            .Select(p => new PurchaseInvoiceResultDto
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
            }).ToListAsync();

    public async Task<PurchaseInvoiceResultDto?> GetByIdAsync(int id) =>
        await db.PurchaseInvoices
            .Include(p => p.Vendor)
            .Include(p => p.Items).ThenInclude(i => i.Part)
            .Where(p => p.PurchaseInvoiceId == id)
            .Select(p => new PurchaseInvoiceResultDto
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
            }).FirstOrDefaultAsync();
}