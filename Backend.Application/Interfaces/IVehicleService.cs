using Backend.Application.DTOs;

namespace Backend.Application.Interfaces;

public interface IVehicleService
{
    Task<VehicleResponseDto> AddAsync(string customerId, CreateVehicleDto dto);
    Task<List<VehicleResponseDto>> GetByCustomerAsync(string customerId);
    Task DeleteAsync(int id, string customerId);
}
