using System.Net;
using System.Net.Mail;
using Backend.Application.Interfaces;
using Backend.Application.Settings;
using Backend.Domain.Entities;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Backend.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly EmailSettings _settings;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IOptions<EmailSettings> settings, ILogger<EmailService> logger)
    {
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task SendEmailAsync(string to, string subject, string body)
    {
        if (string.IsNullOrEmpty(_settings.SmtpHost))
        {
            _logger.LogWarning("SMTP not configured. Skipping email to {To}. Set EmailSettings in appsettings.json.", to);
            return;
        }

        using var message = new MailMessage
        {
            From = new MailAddress(_settings.FromEmail, _settings.FromName),
            Subject = subject,
            Body = body,
            IsBodyHtml = true
        };
        message.To.Add(to);

        using var client = new SmtpClient(_settings.SmtpHost, _settings.SmtpPort)
        {
            Credentials = new NetworkCredential(_settings.SmtpUsername, _settings.SmtpPassword),
            EnableSsl = true
        };

        await client.SendMailAsync(message);
        _logger.LogInformation("Email sent to {To}: {Subject}", to, subject);
    }

    public async Task SendOverdueNoticeAsync(string to, SalesInvoice invoice)
    {
        var daysOverdue = (DateTime.UtcNow - invoice.DueDate).Days;
        var subject = $"Overdue Invoice #{invoice.InvoiceId} - {daysOverdue} Days Past Due";
        var body = $"""
        <h2>Payment Overdue</h2>
        <p>Invoice <strong>#{invoice.InvoiceId}</strong> is <strong>{daysOverdue} days</strong> overdue.</p>
        <p>Due Date: {invoice.DueDate:yyyy-MM-dd}</p>
        <p>Amount Due: <strong>{invoice.TotalAmount:C}</strong></p>
        <p>Please settle immediately to avoid further action.</p>
    """;
        await SendEmailAsync(to, subject, body);
    }
}
