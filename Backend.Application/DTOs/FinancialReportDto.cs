namespace Backend.Application.DTOs
{
    public record FinancialReportDto(
     decimal TotalRevenue,
     decimal TotalExpenses,
     decimal NetProfit,
     List<DailySummary> DailyBreakdown
      );

    public record DailySummary(
            DateTime Date,
            decimal Revenue,
            decimal Expense
        );
}
