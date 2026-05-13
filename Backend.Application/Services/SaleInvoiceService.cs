using Backend.Application.DTOs;
using Backend.Application.Exceptions;
using Backend.Application.Interfaces;
using Backend.Domain.Constants;
using Backend.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Backend.Application.Services;

public class SaleInvoiceService : ISaleInvoiceService
{
    private readonly ISalesInvoiceRepository _salesInvoiceRepository;
    private readonly IPartsRepository _partsRepository;
    private readonly ICurrentUserService _currentUser;
    private readonly UserManager<User> _userManager;

    public SaleInvoiceService(
        ISalesInvoiceRepository salesInvoiceRepository,
        IPartsRepository partsRepository,
        ICurrentUserService currentUser,
        UserManager<User> userManager)
    {
        _salesInvoiceRepository = salesInvoiceRepository;
        _partsRepository = partsRepository;
        _currentUser = currentUser;
        _userManager = userManager;
    }

    public async Task<SaleInvoiceResponseDto> CreateAsync(CreateSaleInvoiceDto dto)
    {
        // Validate customer exists and has Customer role
        var customer = await _userManager.FindByIdAsync(dto.CustomerId)
            ?? throw new NotFoundException($"Customer with ID {dto.CustomerId} not found");

        var roles = await _userManager.GetRolesAsync(customer);
        if (!roles.Contains(Roles.Customer))
            throw new UnauthorizedException("User does not have the Customer role");

        // Staff ID and name from JWT token
        var staffId = _currentUser.UserId
            ?? throw new UnauthorizedException("Staff must be authenticated to create a sale");
        var staffName = _currentUser.FullName ?? "Staff";

        if (dto.Items == null || dto.Items.Count == 0)
            throw new BadRequestException("At least one item is required");

        // Initial stock validation (pre-check before transaction)
        var partIds = dto.Items.Select(i => i.PartId).ToList();
        var parts = await _partsRepository.FindAllAsync(trackChanges: true);
        var partsDict = parts.Where(p => partIds.Contains(p.PartId)).ToDictionary(p => p.PartId);

        var itemsToCreate = new List<(SalesItem Item, Part Part)>();
        foreach (var item in dto.Items)
        {
            if (!partsDict.TryGetValue(item.PartId, out var part))
                throw new NotFoundException($"Part with ID {item.PartId} not found");

            if (item.Quantity <= 0)
                throw new BadRequestException($"Invalid quantity for part '{part.Name}'");

            if (part.StockQuantity < item.Quantity)
                throw new BadRequestException(
                    $"Insufficient stock for '{part.Name}'. Available: {part.StockQuantity}, requested: {item.Quantity}");

            itemsToCreate.Add((new SalesItem
            {
                PartId = item.PartId,
                Quantity = item.Quantity,
                UnitPriceAtSale = part.Price
            }, part));
        }

        // Calculate pricing
        var subtotal = itemsToCreate.Sum(i => i.Part.Price * i.Item.Quantity);
        var discount = subtotal > 5000 ? subtotal * 0.10m : 0;
        var total = subtotal - discount;

        // Create invoice
        var invoice = new SalesInvoice
        {
            CustomerId = dto.CustomerId,
            StaffId = staffId,
            SaleDate = DateTime.UtcNow,
            Subtotal = subtotal,
            DiscountAmount = discount,
            TotalAmount = total,
            PaymentStatus = "Paid"
        };

        // Create invoice with items and reduce stock in a transaction
        // Stock is re-validated inside the transaction with row-level locking
        var createdInvoice = await _salesInvoiceRepository.CreateInvoiceAsync(invoice, itemsToCreate);

        return MapToDto(createdInvoice, customer.FullName, staffName);
    }

    public async Task<List<SaleInvoiceResponseDto>> GetAllAsync()
    {
        var invoices = await _salesInvoiceRepository.GetAllWithDetailsAsync();
        return invoices.Select(i => MapToDto(i,
            i.Customer?.FullName ?? "Unknown",
            i.Staff?.FullName ?? "Unknown")).ToList();
    }

    public async Task<SaleInvoiceResponseDto?> GetByIdAsync(int id)
    {
        var invoice = await _salesInvoiceRepository.GetByIdWithDetailsAsync(id);
        return invoice == null ? null : MapToDto(invoice,
            invoice.Customer?.FullName ?? "Unknown",
            invoice.Staff?.FullName ?? "Unknown");
    }

    public async Task<List<SaleInvoiceResponseDto>> GetByCustomerIdAsync(string customerId)
    {
        var invoices = await _salesInvoiceRepository.GetByCustomerIdWithDetailsAsync(customerId);
        return invoices.Select(i => MapToDto(i,
            i.Customer?.FullName ?? "Unknown",
            i.Staff?.FullName ?? "Unknown")).ToList();
    }

    private static SaleInvoiceResponseDto MapToDto(SalesInvoice invoice, string customerName, string staffName)
    {
        return new SaleInvoiceResponseDto
        {
            InvoiceId = invoice.InvoiceId,
            CustomerId = invoice.CustomerId,
            CustomerName = customerName,
            StaffId = invoice.StaffId,
            StaffName = staffName,
            SaleDate = invoice.SaleDate,
            Subtotal = invoice.Subtotal,
            DiscountAmount = invoice.DiscountAmount,
            TotalAmount = invoice.TotalAmount,
            Items = invoice.Items.Select(i => new SaleInvoiceItemResponseDto
            {
                ItemId = i.ItemId,
                PartId = i.PartId,
                PartName = i.Part?.Name ?? "Unknown",
                Quantity = i.Quantity,
                UnitPriceAtSale = i.UnitPriceAtSale
            }).ToList()
        };
    }
}
