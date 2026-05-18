using Backend.Domain.Entities;

namespace Backend.Application.Interfaces;

public interface IReviewRepository
{
    Task<Review> AddReviewAsync(Review review);
    Task<List<Review>> GetReviewsByCustomerAsync(string customerId);
    Task<List<Review>> GetAllReviewsAsync();
}
