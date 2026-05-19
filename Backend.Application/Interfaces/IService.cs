using Backend.Application.DTOs;
using Backend.Domain.Entities;

namespace Backend.Application.Interfaces;

public interface IPartsService
{
    Task<List<Part>> GetAllAsync();
    Task<Part?> GetByIdAsync(int id);
    Task<Part> CreateAsync(CreateProductDto dto);
    Task<Part> UpdateAsync(int id, UpdateProductDto dto);
    Task<bool> DeleteAsync(int id);
}

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
    Task<bool> AssignRoleAsync(Guid userId, string role);
    Task<List<string>> GetUserRolesAsync(Guid userId);
}
