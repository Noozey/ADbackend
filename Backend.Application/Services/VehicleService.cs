using Backend.Application.DTOs;
using Backend.Application.Interfaces;
using Backend.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Backend.Application.Services;

public class VehicleService : IVehicleService
{
    private readonly ICustomerRepository _repository;
    private readonly ILogger<VehicleService> _logger;

    public VehicleService(ICustomerRepository repository, ILogger<VehicleService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<VehicleResponseDto> AddAsync(string customerId, CreateVehicleDto dto)
    {
        var vehicle = new Vehicle
        {
            CustomerId = customerId,
            VehicleNumber = dto.VehicleNumber,
            Make = dto.Make,
            Model = dto.Model,
            Mileage = dto.Mileage
        };

        var created = await _repository.AddVehicleAsync(vehicle);
        _logger.LogInformation("Vehicle {VehicleId} added for customer {CustomerId}", created.VehicleId, customerId);

        return MapVehicle(created);
    }

    public async Task<List<VehicleResponseDto>> GetByCustomerAsync(string customerId)
    {
        var vehicles = await _repository.GetVehiclesByCustomerAsync(customerId);
        return vehicles.Select(MapVehicle).ToList();
    }

    public async Task DeleteAsync(int id, string customerId)
    {
        var vehicle = await _repository.GetVehicleByIdAsync(id);
        if (vehicle == null || vehicle.CustomerId != customerId)
            return;

        _repository.DeleteVehicle(vehicle);
        await _repository.SaveChangesAsync();
        _logger.LogInformation("Vehicle {VehicleId} deleted by customer {CustomerId}", id, customerId);
    }

    private static VehicleResponseDto MapVehicle(Vehicle v) => new()
    {
        VehicleId = v.VehicleId,
        VehicleNumber = v.VehicleNumber,
        Make = v.Make,
        Model = v.Model,
        Mileage = v.Mileage
    };
}
