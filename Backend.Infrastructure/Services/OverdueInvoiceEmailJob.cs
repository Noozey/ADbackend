// OverdueInvoiceEmailJob.cs
using Backend.Application.Interfaces;
using Backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

public class OverdueInvoiceEmailJob : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<OverdueInvoiceEmailJob> _logger;

    public OverdueInvoiceEmailJob(IServiceScopeFactory scopeFactory, ILogger<OverdueInvoiceEmailJob> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await ProcessOverdueInvoices();
            await Task.Delay(TimeSpan.FromHours(24), stoppingToken); // runs daily
        }
    }

    private async Task ProcessOverdueInvoices()
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

        var cutoff = DateTime.UtcNow.AddDays(-30);

        var overdueInvoices = await db.SalesInvoices
            .Include(i => i.Customer)
            .Where(i => i.PaymentStatus == "Pending" || i.PaymentStatus == "Overdue" && i.DueDate < cutoff)
            .ToListAsync();

        foreach (var invoice in overdueInvoices)
        {
            // Update status
            invoice.PaymentStatus = "Overdue";

            if (invoice.Customer?.Email is not null)
            {
                try
                {
                    await emailService.SendOverdueNoticeAsync(invoice.Customer.Email, invoice);
                    _logger.LogInformation("Overdue notice sent for Invoice #{Id}", invoice.InvoiceId);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to send overdue notice for Invoice #{Id}", invoice.InvoiceId);
                }
            }
        }

        await db.SaveChangesAsync();
    }
}