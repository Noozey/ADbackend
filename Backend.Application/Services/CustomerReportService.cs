using Backend.Application.DTOs;
using Backend.Application.Interfaces;
using Backend.Domain.Constants;
using Backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Backend.Application.Services;

public class CustomerReportService : ICustomerReportService
{
    private readonly ISalesInvoiceRepository _invoiceRepository;
    private readonly ILogger<CustomerReportService> _logger;

    public CustomerReportService(
        ISalesInvoiceRepository invoiceRepository,
        ILogger<CustomerReportService> logger)
    {
        _invoiceRepository = invoiceRepository;
        _logger = logger;
    }

    public async Task<List<HighSpenderReportDto>> GetHighSpendersAsync(
        DateTime? fromDate, DateTime? toDate, int maxResults = 1000)
    {
        _logger.LogInformation(
            "Generating high spenders report from {FromDate} to {ToDate} (max {MaxResults})",
            fromDate?.ToString("yyyy-MM-dd") ?? "earliest",
            toDate?.ToString("yyyy-MM-dd") ?? "latest",
            maxResults);

        IQueryable<SalesInvoice> query = _invoiceRepository.FindAll()
            .Include(i => i.Customer);

        var from = NormalizeDate(fromDate);
        var to = NormalizeDate(toDate);

        if (from.HasValue)
            query = query.Where(i => i.SaleDate >= from.Value);

        if (to.HasValue)
            query = query.Where(i => i.SaleDate <= to.Value);

        var results = await query
            .GroupBy(i => new
            {
                i.CustomerId,
                i.Customer!.FullName,
                i.Customer.Email,
                i.Customer.PhoneNumber
            })
            .Select(g => new HighSpenderReportDto
            {
                CustomerId = g.Key.CustomerId,
                CustomerName = g.Key.FullName,
                Email = g.Key.Email,
                Phone = g.Key.PhoneNumber,
                TotalSpent = g.Sum(i => i.TotalAmount),
                LastPurchaseDate = g.Max(i => i.SaleDate)
            })
            .OrderByDescending(r => r.TotalSpent)
            .Take(maxResults)
            .ToListAsync()
            .ConfigureAwait(false);

        _logger.LogInformation("High spenders report generated with {Count} results", results.Count);
        return results;
    }

    public async Task<List<RegularCustomerReportDto>> GetRegularCustomersAsync(
        DateTime? fromDate, DateTime? toDate, int maxResults = 1000)
    {
        _logger.LogInformation(
            "Generating regular customers report from {FromDate} to {ToDate} (max {MaxResults})",
            fromDate?.ToString("yyyy-MM-dd") ?? "earliest",
            toDate?.ToString("yyyy-MM-dd") ?? "latest",
            maxResults);

        IQueryable<SalesInvoice> query = _invoiceRepository.FindAll()
            .Include(i => i.Customer);

        var from = NormalizeDate(fromDate);
        var to = NormalizeDate(toDate);

        if (from.HasValue)
            query = query.Where(i => i.SaleDate >= from.Value);

        if (to.HasValue)
            query = query.Where(i => i.SaleDate <= to.Value);

        var results = await query
            .GroupBy(i => new
            {
                i.CustomerId,
                i.Customer!.FullName,
                i.Customer.Email,
                i.Customer.PhoneNumber
            })
            .Select(g => new RegularCustomerReportDto
            {
                CustomerId = g.Key.CustomerId,
                CustomerName = g.Key.FullName,
                Email = g.Key.Email,
                Phone = g.Key.PhoneNumber,
                TotalInvoices = g.Count(),
                FirstPurchaseDate = g.Min(i => i.SaleDate),
                LastPurchaseDate = g.Max(i => i.SaleDate)
            })
            .OrderByDescending(r => r.TotalInvoices)
            .Take(maxResults)
            .ToListAsync()
            .ConfigureAwait(false);

        _logger.LogInformation("Regular customers report generated with {Count} results", results.Count);
        return results;
    }

    public async Task<List<PendingCreditReportDto>> GetPendingCreditsAsync(
        DateTime? fromDate, DateTime? toDate, int maxResults = 1000)
    {
        _logger.LogInformation(
            "Generating pending credits report from {FromDate} to {ToDate} (max {MaxResults})",
            fromDate?.ToString("yyyy-MM-dd") ?? "earliest",
            toDate?.ToString("yyyy-MM-dd") ?? "latest",
            maxResults);

        IQueryable<SalesInvoice> query = _invoiceRepository.FindAll()
            .Include(i => i.Customer)
            .Where(i => i.PaymentStatus == PaymentStatuses.Pending || i.PaymentStatus == PaymentStatuses.Overdue);

        var from = NormalizeDate(fromDate);
        var to = NormalizeDate(toDate);

        if (from.HasValue)
            query = query.Where(i => i.SaleDate >= from.Value);

        if (to.HasValue)
            query = query.Where(i => i.SaleDate <= to.Value);

        var invoices = await query
            .OrderByDescending(i => i.DueDate)
            .Take(maxResults)
            .Select(i => new
            {
                i.CustomerId,
                CustomerName = i.Customer!.FullName,
                i.Customer.Email,
                i.Customer.PhoneNumber,
                i.InvoiceId,
                i.SaleDate,
                i.DueDate,
                i.TotalAmount,
                i.PaymentStatus
            })
            .ToListAsync()
            .ConfigureAwait(false);

        var now = DateTime.UtcNow;
        var results = invoices
            .Select(i => new PendingCreditReportDto
            {
                CustomerId = i.CustomerId,
                CustomerName = i.CustomerName,
                Email = i.Email,
                Phone = i.PhoneNumber,
                InvoiceId = i.InvoiceId,
                InvoiceDate = i.SaleDate,
                DueDate = i.DueDate,
                TotalAmount = i.TotalAmount,
                PaymentStatus = i.PaymentStatus,
                DaysOverdue = i.PaymentStatus == PaymentStatuses.Overdue
                    ? (int)(now - i.DueDate).TotalDays
                    : null
            })
            .OrderByDescending(r => r.DaysOverdue ?? 0)
            .ToList();

        _logger.LogInformation("Pending credits report generated with {Count} results", results.Count);
        return results;
    }

    private static DateTime? NormalizeDate(DateTime? date)
    {
        if (!date.HasValue)
            return null;

        var normalized = date.Value.Kind == DateTimeKind.Unspecified
            ? DateTime.SpecifyKind(date.Value, DateTimeKind.Utc)
            : date.Value.ToUniversalTime();

        return normalized.Date;
    }
}
