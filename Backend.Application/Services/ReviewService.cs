using Backend.Application.DTOs;
using Backend.Application.Interfaces;
using Backend.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Backend.Application.Services;

public class ReviewService : IReviewService
{
    private readonly ICustomerRepository _repository;
    private readonly ILogger<ReviewService> _logger;

    public ReviewService(ICustomerRepository repository, ILogger<ReviewService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<ReviewResponseDto> CreateAsync(string customerId, CreateReviewDto dto)
    {
        var review = new Review
        {
            CustomerId = customerId,
            AppointmentId = dto.AppointmentId,
            Content = dto.Content,
            Rating = dto.Rating
        };

        var created = await _repository.AddReviewAsync(review);
        _logger.LogInformation("Review {ReviewId} created by customer {CustomerId}", created.Id, customerId);

        return new ReviewResponseDto
        {
            Id = created.Id,
            CustomerName = "",
            AppointmentId = created.AppointmentId,
            Content = created.Content,
            Rating = created.Rating,
            CreatedAt = created.CreatedAt.ToString("o")
        };
    }

    public async Task<List<ReviewResponseDto>> GetByCustomerAsync(string customerId)
    {
        var reviews = await _repository.GetReviewsByCustomerAsync(customerId);
        return reviews.Select(r => new ReviewResponseDto
        {
            Id = r.Id,
            CustomerName = "",
            AppointmentId = r.AppointmentId,
            Content = r.Content,
            Rating = r.Rating,
            CreatedAt = r.CreatedAt.ToString("o")
        }).ToList();
    }

    public async Task<List<ReviewResponseDto>> GetAllAsync()
    {
        var reviews = await _repository.GetAllReviewsAsync();
        return reviews.Select(r => new ReviewResponseDto
        {
            Id = r.Id,
            CustomerName = r.Customer?.FullName ?? "Unknown",
            AppointmentId = r.AppointmentId,
            Content = r.Content,
            Rating = r.Rating,
            CreatedAt = r.CreatedAt.ToString("o")
        }).ToList();
    }
}
