using Backend.Application.DTOs;
using Backend.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class ReportsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ReportsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("financial")]
        public async Task<ActionResult<FinancialReportDto>> GetFinancialReport(
            [FromQuery] DateTime start,
            [FromQuery] DateTime end)
        {
            if (start.Kind == DateTimeKind.Unspecified)
                start = DateTime.SpecifyKind(start, DateTimeKind.Utc);
            if (end.Kind == DateTimeKind.Unspecified)
                end = DateTime.SpecifyKind(end, DateTimeKind.Utc);

            var sales = await _context.SalesInvoices
                .Where(s => s.SaleDate >= start && s.SaleDate <= end)
                .Select(s => new
                {
                    Date = s.SaleDate,
                    s.TotalAmount
                })
                .ToListAsync();

            var purchases = await _context.PurchaseInvoices
                .Where(p => p.PurchaseDate >= start && p.PurchaseDate <= end)
                .Select(p => new
                {
                    Date = p.PurchaseDate,
                    p.TotalAmount
                })
                .ToListAsync();

            var revenue = sales.Sum(s => s.TotalAmount);
            var expenses = purchases.Sum(p => p.TotalAmount);

            var allDates = sales.Select(s => s.Date)
                .Concat(purchases.Select(p => p.Date))
                .Select(d => d.Date)
                .Distinct()
                .OrderBy(d => d)
                .ToList();

            var breakdown = allDates.Select(d => new DailySummary(
                    d,
                    sales.Where(s => s.Date.Date == d).Sum(s => s.TotalAmount),
                    purchases.Where(p => p.Date.Date == d).Sum(p => p.TotalAmount)
                ))
                .ToList();

            return new FinancialReportDto(
                revenue,
                expenses,
                revenue - expenses,
                breakdown
            );
        }
    }
}
