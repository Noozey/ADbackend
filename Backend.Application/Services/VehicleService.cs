using Backend.Application.DTOs;
using Backend.Application.Interfaces;
using Backend.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Backend.Application.Services;

public class VehicleService : IVehicleService
{
    private readonly IVehicleRepository _repository;
    private readonly ILogger<VehicleService> _logger;

    public VehicleService(IVehicleRepository repository, ILogger<VehicleService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<VehicleDto> AddAsync(string customerId, CreateVehicleDto dto)
    {
        var vehicle = new Vehicle
        {
            CustomerId = customerId,
            VehicleNumber = dto.VehicleNumber,
            Make = dto.Make,
            Model = dto.Model,
            Mileage = dto.Mileage
        };

        _repository.Create(vehicle);
        await _repository.SaveChangesAsync();
        _logger.LogInformation("Vehicle {VehicleId} added for customer {CustomerId}", vehicle.VehicleId, customerId);

        return MapVehicle(vehicle);
    }

    public async Task<List<VehicleDto>> GetByCustomerAsync(string customerId)
    {
        var vehicles = await _repository.GetByCustomerIdAsync(customerId);
        return vehicles.Select(MapVehicle).ToList();
    }

    public async Task DeleteAsync(int id, string customerId)
    {
        var vehicle = await _repository.GetByIdAsync(id);
        if (vehicle == null || vehicle.CustomerId != customerId)
            return;

        _repository.Delete(vehicle);
        await _repository.SaveChangesAsync();
        _logger.LogInformation("Vehicle {VehicleId} deleted by customer {CustomerId}", id, customerId);
    }

    private static VehicleDto MapVehicle(Vehicle v) => new()
    {
        VehicleId = v.VehicleId,
        VehicleNumber = v.VehicleNumber,
        Make = v.Make,
        Model = v.Model,
        Mileage = v.Mileage
    };
}
