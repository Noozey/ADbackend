using Backend.Domain.Entities;

namespace Backend.Application.Interfaces;

public interface IEmailService
{
    Task SendEmailAsync(string to, string subject, string body);
    Task SendOverdueNoticeAsync(string to, SalesInvoice invoice);
}
