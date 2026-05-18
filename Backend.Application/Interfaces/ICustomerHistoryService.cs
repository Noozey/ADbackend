using Backend.Application.DTOs;

namespace Backend.Application.Interfaces;

public interface ICustomerHistoryService
{
    Task<CustomerHistoryDto> GetHistoryAsync(string customerId);
    Task<CustomerOverviewDto> GetOverviewAsync(string customerId);
}
