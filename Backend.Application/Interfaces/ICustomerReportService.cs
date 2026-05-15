using Backend.Application.DTOs;

namespace Backend.Application.Interfaces;

public interface ICustomerReportService
{
    Task<List<HighSpenderReportDto>> GetHighSpendersAsync(DateTime? fromDate, DateTime? toDate, int maxResults = 1000);
    Task<List<RegularCustomerReportDto>> GetRegularCustomersAsync(DateTime? fromDate, DateTime? toDate, int maxResults = 1000);
    Task<List<PendingCreditReportDto>> GetPendingCreditsAsync(DateTime? fromDate, DateTime? toDate, int maxResults = 1000);
}
