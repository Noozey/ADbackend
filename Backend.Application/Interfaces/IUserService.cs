using Backend.Application.DTOs;

namespace Backend.Application.Interfaces;

public interface IUserService
{
    Task<UserDto> CreateUserAsync(CreateUserDto dto);
    Task<IEnumerable<UserDto>> GetAllAsync();
    Task<UserDto> GetByIdAsync(string id);
    Task<UserDto> UpdateAsync(string id, CreateUserDto dto);
    Task DeleteAsync(string id);
}
