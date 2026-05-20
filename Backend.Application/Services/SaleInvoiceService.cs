using System.Text;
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
    private readonly IEmailService _emailService;
    private readonly ILogger<SaleInvoiceService> _logger;

    public SaleInvoiceService(
        ISalesInvoiceRepository salesInvoiceRepository,
        IPartsRepository partsRepository,
        ICurrentUserService currentUser,
        UserManager<User> userManager,
        IEmailService emailService,
        ILogger<SaleInvoiceService> logger)
    {
        _salesInvoiceRepository = salesInvoiceRepository;
        _partsRepository = partsRepository;
        _currentUser = currentUser;
        _userManager = userManager;
        _emailService = emailService;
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

    public async Task<PagedSaleInvoiceResponseDto> GetPagedAsync(int page, int pageSize)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var totalCount = await _salesInvoiceRepository.CountAllAsync();
        var invoices = await _salesInvoiceRepository.GetPagedWithDetailsAsync(page, pageSize);
        var items = invoices.Select(i => MapToDto(i,
            i.Customer?.FullName ?? "Unknown",
            i.Staff?.FullName ?? "Unknown")).ToList();

        return new PagedSaleInvoiceResponseDto
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        };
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

    public async Task<SaleInvoiceResponseDto> UpdatePaymentStatusAsync(int id, string status)
    {
        if (string.IsNullOrWhiteSpace(status))
            throw new BadRequestException("Payment status is required");

        var validStatuses = new[] { PaymentStatuses.Paid, PaymentStatuses.Pending, PaymentStatuses.Overdue };
        if (!validStatuses.Contains(status, StringComparer.OrdinalIgnoreCase))
            throw new BadRequestException($"Payment status must be one of: {string.Join(", ", validStatuses)}");

        var invoice = await _salesInvoiceRepository.GetByIdWithDetailsAsync(id)
            ?? throw new NotFoundException($"Invoice {id} not found");

        invoice.PaymentStatus = status;
        await _salesInvoiceRepository.SaveChangesAsync();

        _logger.LogInformation("Invoice {InvoiceId} payment status updated to {Status}", id, status);

        return MapToDto(invoice,
            invoice.Customer?.FullName ?? "Unknown",
            invoice.Staff?.FullName ?? "Unknown");
    }

    public async Task SendInvoiceEmailAsync(int invoiceId)
    {
        var invoice = await _salesInvoiceRepository.GetByIdWithDetailsAsync(invoiceId)
            ?? throw new NotFoundException($"Invoice {invoiceId} not found");

        var customer = await _userManager.FindByIdAsync(invoice.CustomerId)
            ?? throw new NotFoundException($"Customer not found");

        if (string.IsNullOrEmpty(customer.Email))
            throw new BadRequestException("Customer has no email address on file");

        var staffName = invoice.Staff?.FullName ?? "Staff";
        var body = BuildInvoiceHtml(invoice, customer.FullName, staffName);

        await _emailService.SendEmailAsync(customer.Email, $"Invoice #{invoice.InvoiceId} from ADbackend", body);
        _logger.LogInformation("Invoice {InvoiceId} emailed to {Email}", invoiceId, customer.Email);
    }

    private static string BuildInvoiceHtml(SalesInvoice invoice, string customerName, string staffName)
    {
        var sb = new StringBuilder();
        sb.AppendLine("<!DOCTYPE html><html><head><meta charset='utf-8'><style>");
        sb.AppendLine("body{font-family:Arial,sans-serif;margin:0;padding:20px;color:#333}");
        sb.AppendLine("h1{color:#1a1a1a;border-bottom:2px solid #e5e7eb;padding-bottom:8px}");
        sb.AppendLine("table{width:100%;border-collapse:collapse;margin:16px 0}");
        sb.AppendLine("th,td{padding:10px 12px;text-align:left;border-bottom:1px solid #e5e7eb}");
        sb.AppendLine("th{background:#f9fafb;font-weight:600}");
        sb.AppendLine(".total-row td{font-weight:bold;border-top:2px solid #333}");
        sb.AppendLine(".footer{margin-top:24px;font-size:12px;color:#6b7280}");
        sb.AppendLine("</style></head><body>");
        sb.AppendLine($"<h1>Invoice #{invoice.InvoiceId}</h1>");
        sb.AppendLine($"<p><strong>Customer:</strong> {customerName}</p>");
        sb.AppendLine($"<p><strong>Staff:</strong> {staffName}</p>");
        sb.AppendLine($"<p><strong>Date:</strong> {invoice.SaleDate:MMMM dd, yyyy}</p>");
        sb.AppendLine($"<p><strong>Due Date:</strong> {invoice.DueDate:MMMM dd, yyyy}</p>");
        sb.AppendLine($"<p><strong>Payment Status:</strong> {invoice.PaymentStatus}</p>");
        sb.AppendLine("<table><thead><tr><th>Item</th><th>Qty</th><th>Price</th><th>Total</th></tr></thead><tbody>");

        foreach (var item in invoice.Items)
        {
            var lineTotal = item.Quantity * item.UnitPriceAtSale;
            var partName = item.Part?.Name ?? $"Part #{item.PartId}";
            sb.AppendLine($"<tr><td>{partName}</td><td>{item.Quantity}</td><td>Rs.{item.UnitPriceAtSale:F2}</td><td>Rs.{lineTotal:F2}</td></tr>");
        }

        sb.AppendLine("</tbody></table>");
        sb.AppendLine($"<p><strong>Subtotal:</strong> Rs.{invoice.Subtotal:F2}</p>");
        if (invoice.DiscountAmount > 0)
            sb.AppendLine($"<p style='color:#16a34a'><strong>Discount:</strong> -Rs.{invoice.DiscountAmount:F2}</p>");
        sb.AppendLine($"<h2>Total: Rs.{invoice.TotalAmount:F2}</h2>");
        sb.AppendLine("<div class='footer'><p>Thank you for your business!</p></div>");
        sb.AppendLine("</body></html>");
        return sb.ToString();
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
