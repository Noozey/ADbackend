using Backend.Application.DTOs;
using Backend.Application.Interfaces;
using Backend.Domain.Constants;
using Backend.Domain.Entities;
using Backend.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

/// <summary>
/// Admin purchase invoice endpoints.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = PolicyNames.AdminOnly)]
public class PurchasesController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ICurrentUserService _currentUserService;

    public PurchasesController(AppDbContext db, ICurrentUserService currentUserService)
    {
        _db = db;
        _currentUserService = currentUserService;
    }

    /// <summary>
    /// Gets all purchase invoices.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PurchaseInvoiceDto>>> GetAll()
    {
        var purchases = await _db.PurchaseInvoices
            .Include(p => p.Vendor)
            .OrderByDescending(p => p.Date)
            .ToListAsync();

        var purchaseIds = purchases.Select(p => p.PurchaseId).ToList();
        var items = await _db.PurchaseItems
            .Include(i => i.Part)
            .Where(i => purchaseIds.Contains(i.PurchaseId))
            .ToListAsync();

        var results = purchases.Select(p => new PurchaseInvoiceDto
        {
            PurchaseId = p.PurchaseId,
            VendorId = p.VendorId,
            VendorName = p.Vendor?.Name ?? string.Empty,
            AdminId = p.AdminId,
            Date = p.Date,
            TotalAmount = p.TotalAmount,
            Items = items
                .Where(i => i.PurchaseId == p.PurchaseId)
                .Select(i => new PurchaseItemDto
                {
                    ItemId = i.ItemId,
                    PartId = i.PartId,
                    PartName = i.Part?.Name ?? string.Empty,
                    Quantity = i.Quantity,
                    UnitPrice = i.Part?.Price ?? 0m,
                    LineTotal = (i.Part?.Price ?? 0m) * i.Quantity
                })
                .ToList()
        }).ToList();

        return Ok(results);
    }

    /// <summary>
    /// Gets a purchase invoice by id.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<PurchaseInvoiceDto>> GetById(int id)
    {
        var purchase = await _db.PurchaseInvoices
            .Include(p => p.Vendor)
            .FirstOrDefaultAsync(p => p.PurchaseId == id);

        if (purchase is null)
        {
            return NotFound();
        }

        var items = await _db.PurchaseItems
            .Include(i => i.Part)
            .Where(i => i.PurchaseId == id)
            .ToListAsync();

        return Ok(new PurchaseInvoiceDto
        {
            PurchaseId = purchase.PurchaseId,
            VendorId = purchase.VendorId,
            VendorName = purchase.Vendor?.Name ?? string.Empty,
            AdminId = purchase.AdminId,
            Date = purchase.Date,
            TotalAmount = purchase.TotalAmount,
            Items = items.Select(i => new PurchaseItemDto
            {
                ItemId = i.ItemId,
                PartId = i.PartId,
                PartName = i.Part?.Name ?? string.Empty,
                Quantity = i.Quantity,
                UnitPrice = i.Part?.Price ?? 0m,
                LineTotal = (i.Part?.Price ?? 0m) * i.Quantity
            }).ToList()
        });
    }

    /// <summary>
    /// Creates a purchase invoice and updates part stock.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<PurchaseInvoiceDto>> Create([FromBody] CreatePurchaseInvoiceDto dto)
    {
        if (dto.Items.Count == 0)
        {
            return BadRequest("At least one purchase item is required.");
        }

        var adminId = string.IsNullOrWhiteSpace(dto.AdminId) ? _currentUserService.UserId : dto.AdminId;
        if (string.IsNullOrWhiteSpace(adminId))
        {
            return BadRequest("Admin id is required.");
        }

        var vendorExists = await _db.Vendors.AnyAsync(v => v.VendorId == dto.VendorId);
        if (!vendorExists)
        {
            return BadRequest("Vendor not found.");
        }

        var partIds = dto.Items.Select(i => i.PartId).Distinct().ToList();
        var parts = await _db.Parts.Where(p => partIds.Contains(p.PartId)).ToListAsync();
        if (parts.Count != partIds.Count)
        {
            return BadRequest("One or more parts were not found.");
        }

        var purchaseDate = dto.Date ?? DateTime.UtcNow;
        var totalAmount = 0m;

        foreach (var item in dto.Items)
        {
            if (item.Quantity <= 0)
            {
                return BadRequest("Item quantities must be greater than zero.");
            }

            var part = parts.First(p => p.PartId == item.PartId);
            totalAmount += part.Price * item.Quantity;
        }

        var purchase = new PurchaseInvoice
        {
            VendorId = dto.VendorId,
            AdminId = adminId,
            Date = purchaseDate,
            TotalAmount = totalAmount
        };

        _db.PurchaseInvoices.Add(purchase);
        await _db.SaveChangesAsync();

        var purchaseItems = new List<PurchaseItem>();
        foreach (var item in dto.Items)
        {
            var part = parts.First(p => p.PartId == item.PartId);
            part.StockQuantity += item.Quantity;
            part.UpdatedAt = DateTime.UtcNow;

            var purchaseItem = new PurchaseItem
            {
                PurchaseId = purchase.PurchaseId,
                PartId = part.PartId,
                Quantity = item.Quantity
            };

            purchaseItems.Add(purchaseItem);
        }

        _db.PurchaseItems.AddRange(purchaseItems);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = purchase.PurchaseId }, new PurchaseInvoiceDto
        {
            PurchaseId = purchase.PurchaseId,
            VendorId = purchase.VendorId,
            VendorName = (await _db.Vendors.FindAsync(dto.VendorId))?.Name ?? string.Empty,
            AdminId = purchase.AdminId,
            Date = purchase.Date,
            TotalAmount = purchase.TotalAmount,
            Items = purchaseItems.Select(i => new PurchaseItemDto
            {
                ItemId = i.ItemId,
                PartId = i.PartId,
                PartName = parts.First(p => p.PartId == i.PartId).Name,
                Quantity = i.Quantity,
                UnitPrice = parts.First(p => p.PartId == i.PartId).Price,
                LineTotal = parts.First(p => p.PartId == i.PartId).Price * i.Quantity
            }).ToList()
        });
    }

    /// <summary>
    /// Updates a purchase invoice and recalculates part stock.
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdatePurchaseInvoiceDto dto)
    {
        var purchase = await _db.PurchaseInvoices.FirstOrDefaultAsync(p => p.PurchaseId == id);
        if (purchase is null)
        {
            return NotFound();
        }

        var adminId = string.IsNullOrWhiteSpace(dto.AdminId) ? _currentUserService.UserId : dto.AdminId;
        if (string.IsNullOrWhiteSpace(adminId))
        {
            return BadRequest("Admin id is required.");
        }

        if (dto.Items.Count == 0)
        {
            return BadRequest("At least one purchase item is required.");
        }

        var vendorExists = await _db.Vendors.AnyAsync(v => v.VendorId == dto.VendorId);
        if (!vendorExists)
        {
            return BadRequest("Vendor not found.");
        }

        var partIds = dto.Items.Select(i => i.PartId).Distinct().ToList();
        var parts = await _db.Parts.Where(p => partIds.Contains(p.PartId)).ToListAsync();
        if (parts.Count != partIds.Count)
        {
            return BadRequest("One or more parts were not found.");
        }

        foreach (var item in dto.Items)
        {
            if (item.Quantity <= 0)
            {
                return BadRequest("Item quantities must be greater than zero.");
            }
        }

        var oldItems = await _db.PurchaseItems.Where(i => i.PurchaseId == id).ToListAsync();
        var oldPartIds = oldItems.Select(i => i.PartId).Distinct().ToList();
        var oldParts = await _db.Parts.Where(p => oldPartIds.Contains(p.PartId)).ToListAsync();

        foreach (var item in oldItems)
        {
            var part = oldParts.First(p => p.PartId == item.PartId);
            part.StockQuantity -= item.Quantity;
            part.UpdatedAt = DateTime.UtcNow;
        }

        _db.PurchaseItems.RemoveRange(oldItems);

        foreach (var item in dto.Items)
        {
            var part = parts.First(p => p.PartId == item.PartId);
            part.StockQuantity += item.Quantity;
            part.UpdatedAt = DateTime.UtcNow;
        }

        purchase.VendorId = dto.VendorId;
        purchase.AdminId = adminId;
        purchase.Date = dto.Date ?? purchase.Date;
        purchase.TotalAmount = dto.Items.Sum(i => parts.First(p => p.PartId == i.PartId).Price * i.Quantity);

        var newItems = dto.Items.Select(i => new PurchaseItem
        {
            PurchaseId = purchase.PurchaseId,
            PartId = i.PartId,
            Quantity = i.Quantity
        }).ToList();

        _db.PurchaseItems.AddRange(newItems);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Deletes a purchase invoice and reverts part stock.
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var purchase = await _db.PurchaseInvoices.FirstOrDefaultAsync(p => p.PurchaseId == id);
        if (purchase is null)
        {
            return NotFound();
        }

        var items = await _db.PurchaseItems.Where(i => i.PurchaseId == id).ToListAsync();
        var partIds = items.Select(i => i.PartId).Distinct().ToList();
        var parts = await _db.Parts.Where(p => partIds.Contains(p.PartId)).ToListAsync();

        foreach (var item in items)
        {
            var part = parts.First(p => p.PartId == item.PartId);
            part.StockQuantity -= item.Quantity;
            part.UpdatedAt = DateTime.UtcNow;
        }

        _db.PurchaseItems.RemoveRange(items);
        _db.PurchaseInvoices.Remove(purchase);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
