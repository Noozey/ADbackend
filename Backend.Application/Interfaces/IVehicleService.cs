using Backend.Application.DTOs;

namespace Backend.Application.Interfaces;

public interface IVehicleService
{
    Task<VehicleDto> AddAsync(string customerId, CreateVehicleDto dto);
    Task<List<VehicleDto>> GetByCustomerAsync(string customerId);
    Task DeleteAsync(int id, string customerId);
}
