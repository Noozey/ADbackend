using Backend.Application.DTOs;

namespace Backend.Application.Interfaces;

public interface IStaffCustomerService
{
    Task<UserDto> RegisterCustomerWithVehicleAsync(CreateCustomerWithVehicleDto dto);
}
