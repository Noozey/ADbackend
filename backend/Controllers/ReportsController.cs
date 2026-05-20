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

        private async Task<FinancialReportDto> BuildReport(DateTime start, DateTime end)
        {
            var sales = await _context.SalesInvoices
                .Where(s => s.SaleDate >= start && s.SaleDate <= end)
                .Select(s => new { Date = s.SaleDate, s.TotalAmount })
                .ToListAsync();

            var purchases = await _context.PurchaseInvoices
                .Where(p => p.PurchaseDate >= start && p.PurchaseDate <= end)
                .Select(p => new { Date = p.PurchaseDate, p.TotalAmount })
                .ToListAsync();

            var revenue = sales.Sum(s => s.TotalAmount);
            var expenses = purchases.Sum(p => p.TotalAmount);

            var breakdown = sales.Select(s => s.Date.Date)
                .Concat(purchases.Select(p => p.Date.Date))
                .Distinct()
                .OrderBy(d => d)
                .Select(d => new DailySummary(
                    d,
                    sales.Where(s => s.Date.Date == d).Sum(s => s.TotalAmount),
                    purchases.Where(p => p.Date.Date == d).Sum(p => p.TotalAmount)))
                .ToList();

            return new FinancialReportDto(revenue, expenses, revenue - expenses, breakdown);
        }

        private static (DateTime start, DateTime end) ToUtcRange(DateTime s, DateTime e) =>
            (DateTime.SpecifyKind(s, DateTimeKind.Utc),
             DateTime.SpecifyKind(e, DateTimeKind.Utc));

        [HttpGet("financial/daily")]
        public async Task<ActionResult<FinancialReportDto>> GetDailyReport(
            [FromQuery] DateTime date)
        {
            var (start, end) = ToUtcRange(date.Date, date.Date.AddDays(1).AddTicks(-1));
            return await BuildReport(start, end);
        }

        [HttpGet("financial/monthly")]
        public async Task<ActionResult<FinancialReportDto>> GetMonthlyReport(
            [FromQuery] int year, [FromQuery] int month)
        {
            var start = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
            var end = start.AddMonths(1).AddTicks(-1);
            return await BuildReport(start, end);
        }

        [HttpGet("financial/yearly")]
        public async Task<ActionResult<FinancialReportDto>> GetYearlyReport(
            [FromQuery] int year)
        {
            var start = new DateTime(year, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var end = start.AddYears(1).AddTicks(-1);
            return await BuildReport(start, end);
        }
    }
}