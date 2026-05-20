using Backend.Application.DTOs;

namespace Backend.Application.Interfaces;

public interface IPartRequestService
{
    Task<PartRequestResponseDto> SubmitAsync(string customerId, SubmitPartRequestDto dto);
    Task<List<PartRequestResponseDto>> GetByCustomerAsync(string customerId);
    Task<List<PartRequestResponseDto>> GetAllAsync(string? status = null);
    Task<PartRequestResponseDto> UpdateStatusAsync(int id, UpdatePartRequestStatusDto dto);
}
