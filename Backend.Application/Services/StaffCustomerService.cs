using Backend.Application.DTOs;
using Backend.Application.Exceptions;
using Backend.Application.Interfaces;
using Backend.Domain.Constants;
using Backend.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Backend.Application.Services;

public class StaffCustomerService : IStaffCustomerService
{
    private readonly UserManager<User> _userManager;
    private readonly IVehicleRepository _vehicleRepository;

    public StaffCustomerService(UserManager<User> userManager, IVehicleRepository vehicleRepository)
    {
        _userManager = userManager;
        _vehicleRepository = vehicleRepository;
    }

    public async Task<UserDto> RegisterCustomerWithVehicleAsync(CreateCustomerWithVehicleDto dto)
    {
        var existing = await _userManager.FindByEmailAsync(dto.Email);
        if (existing is not null)
            throw new BadRequestException("A user with this email already exists.");

        var user = new User
        {
            UserName = dto.Email,
            Email = dto.Email,
            FullName = dto.FullName,
            PhoneNumber = dto.Phone,
            Address = dto.Address,
            IsActive = true
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            var errors = result.Errors.ToDictionary(e => e.Code, e => new[] { e.Description });
            throw new ValidationException(errors);
        }

        await _userManager.AddToRoleAsync(user, Roles.Customer);

        var vehicle = new Vehicle
        {
            CustomerId = user.Id,
            VehicleNumber = dto.Vehicle.VehicleNumber,
            Make = dto.Vehicle.Make,
            Model = dto.Vehicle.Model,
            Mileage = dto.Vehicle.Mileage
        };

        _vehicleRepository.Create(vehicle);
        await _vehicleRepository.SaveChangesAsync();

        return new UserDto
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            FullName = user.FullName,
            PhoneNumber = user.PhoneNumber,
            IsActive = user.IsActive,
            Roles = new List<string> { Roles.Customer }
        };
    }
}
