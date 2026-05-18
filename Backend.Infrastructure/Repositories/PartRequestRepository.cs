using Backend.Application.Interfaces;
using Backend.Domain.Entities;
using Backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Backend.Infrastructure.Repositories;

public class PartRequestRepository : IPartRequestRepository
{
    private readonly AppDbContext _context;

    public PartRequestRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PartRequest> AddPartRequestAsync(PartRequest request)
    {
        _context.PartRequests.Add(request);
        await _context.SaveChangesAsync();
        return request;
    }

    public async Task<List<PartRequest>> GetPartRequestsByCustomerAsync(string customerId)
    {
        return await _context.PartRequests
            .Where(pr => pr.CustomerId == customerId)
            .OrderByDescending(pr => pr.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<PartRequest>> GetAllPartRequestsAsync()
    {
        return await _context.PartRequests
            .Include(pr => pr.Customer)
            .OrderByDescending(pr => pr.CreatedAt)
            .ToListAsync();
    }

    public async Task<PartRequest?> GetPartRequestByIdAsync(int id)
    {
        return await _context.PartRequests.FindAsync(id);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
