using Backend.Application.DTOs;
using Backend.Application.Interfaces;
using Backend.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Backend.Application.Services;

public class PartRequestService : IPartRequestService
{
    private readonly IPartRequestRepository _repository;
    private readonly ILogger<PartRequestService> _logger;

    public PartRequestService(IPartRequestRepository repository, ILogger<PartRequestService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<PartRequestResponseDto> SubmitAsync(string customerId, SubmitPartRequestDto dto)
    {
        var request = new PartRequest
        {
            CustomerId = customerId,
            PartName = dto.PartName,
            Description = dto.Description,
            Status = "Pending"
        };

        var created = await _repository.AddPartRequestAsync(request);
        _logger.LogInformation("Part request {RequestId} submitted by customer {CustomerId}", created.Id, customerId);

        return new PartRequestResponseDto
        {
            Id = created.Id,
            CustomerName = "",
            PartName = created.PartName,
            Description = created.Description,
            Status = created.Status,
            CreatedAt = created.CreatedAt.ToString("o")
        };
    }

    public async Task<List<PartRequestResponseDto>> GetByCustomerAsync(string customerId)
    {
        var requests = await _repository.GetPartRequestsByCustomerAsync(customerId);
        return requests.Select(r => new PartRequestResponseDto
        {
            Id = r.Id,
            CustomerName = "",
            PartName = r.PartName,
            Description = r.Description,
            Status = r.Status,
            CreatedAt = r.CreatedAt.ToString("o")
        }).ToList();
    }

    public async Task<List<PartRequestResponseDto>> GetAllAsync(string? status = null)
    {
        var requests = await _repository.GetAllPartRequestsAsync(status);
        return requests.Select(r => new PartRequestResponseDto
        {
            Id = r.Id,
            CustomerName = r.Customer?.FullName ?? "Unknown",
            PartName = r.PartName,
            Description = r.Description,
            Status = r.Status,
            CreatedAt = r.CreatedAt.ToString("o")
        }).ToList();
    }

    public async Task<PartRequestResponseDto> UpdateStatusAsync(int id, UpdatePartRequestStatusDto dto)
    {
        var request = await _repository.GetPartRequestByIdAsync(id)
            ?? throw new KeyNotFoundException($"Part request {id} not found");

        if (string.IsNullOrWhiteSpace(dto.Status))
        {
            throw new ArgumentException("Status is required", nameof(dto));
        }

        request.Status = dto.Status;
        await _repository.SaveChangesAsync();
        _logger.LogInformation("Part request {RequestId} status updated to {Status}", id, dto.Status);

        return new PartRequestResponseDto
        {
            Id = request.Id,
            CustomerName = "",
            PartName = request.PartName,
            Description = request.Description,
            Status = request.Status,
            CreatedAt = request.CreatedAt.ToString("o")
        };
    }
}
