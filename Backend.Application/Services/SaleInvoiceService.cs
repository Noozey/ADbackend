using Backend.Application.DTOs;
using Backend.Application.Exceptions;
using Backend.Application.Interfaces;
using Backend.Domain.Constants;
using Backend.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace Backend.Application.Services;

public class SaleInvoiceService : ISaleInvoiceService
{
    private readonly ISalesInvoiceRepository _salesInvoiceRepository;
    private readonly IPartsRepository _partsRepository;
    private readonly ICurrentUserService _currentUser;
    private readonly UserManager<User> _userManager;
    private readonly ILogger<SaleInvoiceService> _logger;

    public SaleInvoiceService(
        ISalesInvoiceRepository salesInvoiceRepository,
        IPartsRepository partsRepository,
        ICurrentUserService currentUser,
        UserManager<User> userManager,
        ILogger<SaleInvoiceService> logger)
    {
        _salesInvoiceRepository = salesInvoiceRepository;
        _partsRepository = partsRepository;
        _currentUser = currentUser;
        _userManager = userManager;
        _logger = logger;
    }

    /// <summary>
    /// Creates a sales invoice for a customer with items and automatic stock reduction.
    /// Validates customer role, stock availability, and executes atomically with row-level locking.
    /// </summary>
    /// <param name="dto">Contains CustomerId, Items list with PartId and Quantity</param>
    /// <returns>Invoice response with calculated totals and discount</returns>
    /// <exception cref="NotFoundException">Customer or Part not found</exception>
    /// <exception cref="UnauthorizedException">Customer lacks Customer role or staff not authenticated</exception>
    /// <exception cref="BadRequestException">Invalid item quantity or insufficient stock</exception>
    public async Task<SaleInvoiceResponseDto> CreateAsync(CreateSaleInvoiceDto dto)
    {
        _logger.LogInformation("Creating invoice for Customer {CustomerId}", dto.CustomerId);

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
        var partIds = dto.Items.Select(i => i.PartId).Distinct().ToList();
        var parts = (await _partsRepository.GetByIdsAsync(partIds)).ToList();
        var partsDict = parts.ToDictionary(p => p.PartId);

        var itemsToCreate = new List<(SalesItem Item, Part Part)>();
        foreach (var item in dto.Items)
        {
            if (!partsDict.TryGetValue(item.PartId, out var part))
                throw new NotFoundException($"Part with ID {item.PartId} not found");

            if (item.Quantity <= 0)
                throw new BadRequestException($"Invalid quantity for part '{part.Name}'");

            if (part.StockQuantity < item.Quantity)
            {
                _logger.LogWarning("Insufficient stock for Part {PartId}: Available {Available}, Requested {Requested}",
                    item.PartId, part.StockQuantity, item.Quantity);
                throw new BadRequestException(
                    $"Insufficient stock for '{part.Name}'. Available: {part.StockQuantity}, requested: {item.Quantity}");
            }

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
        var paymentStatus = dto.PaymentStatus ?? "Paid";
        var dueDate = dto.DueDate.HasValue
            ? DateTime.SpecifyKind(dto.DueDate.Value, DateTimeKind.Utc)
            : (paymentStatus == "Paid" ? DateTime.UtcNow : DateTime.UtcNow.AddDays(30));

        var invoice = new SalesInvoice
        {
            CustomerId = dto.CustomerId,
            StaffId = staffId,
            SaleDate = DateTime.UtcNow,
            DueDate = dueDate,
            Subtotal = subtotal,
            DiscountAmount = discount,
            TotalAmount = total,
            PaymentStatus = paymentStatus
        };

        _logger.LogInformation("Invoice prepared: Subtotal {Subtotal}, Discount {Discount}, Total {Total}",
            subtotal, discount, total);

        // Create invoice with items and reduce stock in a transaction
        // Stock is re-validated inside the transaction with row-level locking
        var createdInvoice = await _salesInvoiceRepository.CreateInvoiceAsync(invoice, itemsToCreate);

        _logger.LogInformation("Invoice {InvoiceId} created successfully for Customer {CustomerId}",
            createdInvoice.InvoiceId, dto.CustomerId);

        return MapToDto(createdInvoice, customer.FullName, staffName);
    }

    public async Task<SaleInvoiceResponseDto> CreateForCustomerAsync(string customerId, CreateCustomerSaleInvoiceDto dto)
    {
        _logger.LogInformation("Creating customer invoice for Customer {CustomerId}", customerId);

        var customer = await _userManager.FindByIdAsync(customerId)
            ?? throw new NotFoundException($"Customer with ID {customerId} not found");

        var roles = await _userManager.GetRolesAsync(customer);
        if (!roles.Contains(Roles.Customer))
            throw new UnauthorizedException("User does not have the Customer role");

        if (dto.Items == null || dto.Items.Count == 0)
            throw new BadRequestException("At least one item is required");

        var partIds = dto.Items.Select(i => i.PartId).Distinct().ToList();
        var parts = (await _partsRepository.GetByIdsAsync(partIds)).ToList();
        var partsDict = parts.ToDictionary(p => p.PartId);

        var itemsToCreate = new List<(SalesItem Item, Part Part)>();
        foreach (var item in dto.Items)
        {
            if (!partsDict.TryGetValue(item.PartId, out var part))
                throw new NotFoundException($"Part with ID {item.PartId} not found");

            if (item.Quantity <= 0)
                throw new BadRequestException($"Invalid quantity for part '{part.Name}'");

            if (part.StockQuantity < item.Quantity)
            {
                _logger.LogWarning("Insufficient stock for Part {PartId}: Available {Available}, Requested {Requested}",
                    item.PartId, part.StockQuantity, item.Quantity);
                throw new BadRequestException(
                    $"Insufficient stock for '{part.Name}'. Available: {part.StockQuantity}, requested: {item.Quantity}");
            }

            itemsToCreate.Add((new SalesItem
            {
                PartId = item.PartId,
                Quantity = item.Quantity,
                UnitPriceAtSale = part.Price
            }, part));
        }

        var subtotal = itemsToCreate.Sum(i => i.Part.Price * i.Item.Quantity);
        var discount = subtotal > 5000 ? subtotal * 0.10m : 0;
        var total = subtotal - discount;

        var paymentStatus = dto.PaymentStatus ?? "Paid";
        var dueDate = dto.DueDate.HasValue
            ? DateTime.SpecifyKind(dto.DueDate.Value, DateTimeKind.Utc)
            : (paymentStatus == "Paid" ? DateTime.UtcNow : DateTime.UtcNow.AddDays(30));

        var invoice = new SalesInvoice
        {
            CustomerId = customerId,
            StaffId = customerId,
            SaleDate = DateTime.UtcNow,
            DueDate = dueDate,
            Subtotal = subtotal,
            DiscountAmount = discount,
            TotalAmount = total,
            PaymentStatus = paymentStatus
        };

        var createdInvoice = await _salesInvoiceRepository.CreateInvoiceAsync(invoice, itemsToCreate);

        return MapToDto(createdInvoice, customer.FullName, string.Empty);
    }

    /// <summary>
    /// Retrieves all sales invoices with customer and staff details.
    /// </summary>
    /// <returns>List of invoice DTOs</returns>
    public async Task<List<SaleInvoiceResponseDto>> GetAllAsync()
    {
        var invoices = await _salesInvoiceRepository.GetAllWithDetailsAsync();
        return invoices.Select(i => MapToDto(i,
            i.Customer?.FullName ?? "Unknown",
            i.Staff?.FullName ?? "Unknown")).ToList();
    }

    /// <summary>
    /// Retrieves a single invoice by ID with related items.
    /// </summary>
    /// <param name="id">Invoice ID</param>
    /// <returns>Invoice DTO or null if not found</returns>
    public async Task<SaleInvoiceResponseDto?> GetByIdAsync(int id)
    {
        var invoice = await _salesInvoiceRepository.GetByIdWithDetailsAsync(id);
        return invoice == null ? null : MapToDto(invoice,
            invoice.Customer?.FullName ?? "Unknown",
            invoice.Staff?.FullName ?? "Unknown");
    }

    /// <summary>
    /// Retrieves all invoices for a specific customer.
    /// </summary>
    /// <param name="customerId">Customer user ID</param>
    /// <returns>List of invoices for that customer</returns>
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
            DueDate = invoice.DueDate,
            Subtotal = invoice.Subtotal,
            DiscountAmount = invoice.DiscountAmount,
            TotalAmount = invoice.TotalAmount,
            PaymentStatus = invoice.PaymentStatus,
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
