using Backend.Application.DTOs;

namespace Backend.Application.Interfaces;

public interface IReviewService
{
    Task<ReviewResponseDto> CreateAsync(string customerId, CreateReviewDto dto);
    Task<List<ReviewResponseDto>> GetByCustomerAsync(string customerId);
    Task<List<ReviewResponseDto>> GetAllAsync();
}
