using Backend.Domain.Entities;

namespace Backend.Application.Interfaces;

public interface IPartRequestRepository
{
    Task<PartRequest> AddPartRequestAsync(PartRequest request);
    Task<List<PartRequest>> GetPartRequestsByCustomerAsync(string customerId);
    Task<List<PartRequest>> GetAllPartRequestsAsync(string? status = null);
    Task<PartRequest?> GetPartRequestByIdAsync(int id);
    Task SaveChangesAsync();
}
