using Backend.Application.DTOs;
using Backend.Application.Exceptions;
using Backend.Application.Interfaces;
using Backend.Domain.Constants;
using Backend.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Backend.Application.Services;

public class UserService(
    UserManager<User> userManager,
    RoleManager<IdentityRole> roleManager) : IUserService
{
    public async Task<UserDto> CreateUserAsync(CreateUserDto dto)
    {
        if (!Roles.All.Contains(dto.Role))
            throw new ValidationException(nameof(dto.Role), $"Role must be one of: {string.Join(", ", Roles.All)}.");

        if (!await roleManager.RoleExistsAsync(dto.Role))
            throw new BadRequestException($"Role '{dto.Role}' does not exist.");

        var existing = await userManager.FindByEmailAsync(dto.Email);
        if (existing is not null)
            throw new BadRequestException("A user with this email already exists.");

        var user = new User
        {
            UserName = dto.Email,
            Email = dto.Email,
            FullName = dto.FullName,
            PhoneNumber = dto.Phone,
            IsActive = true
        };

        var result = await userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            var errors = result.Errors.ToDictionary(e => e.Code, e => new[] { e.Description });
            throw new ValidationException(errors);
        }

        await userManager.AddToRoleAsync(user, dto.Role);

        return await MapToDtoAsync(user);
    }

    public async Task<IEnumerable<UserDto>> GetAllAsync()
    {
        var users = await userManager.Users.ToListAsync();
        var dtos = new List<UserDto>();
        foreach (var u in users)
            dtos.Add(await MapToDtoAsync(u));
        return dtos;
    }

    public async Task<UserDto> GetByIdAsync(string id)
    {
        var user = await userManager.FindByIdAsync(id)
            ?? throw new NotFoundException($"User with id '{id}' was not found.");
        return await MapToDtoAsync(user);
    }

    public async Task<UserDto> UpdateAsync(string id, CreateUserDto dto)
    {
        var user = await userManager.FindByIdAsync(id)
            ?? throw new NotFoundException($"User with id '{id}' was not found.");

        user.FullName = dto.FullName;
        user.PhoneNumber = dto.Phone;

        if (!string.IsNullOrEmpty(dto.Password))
        {
            var removeResult = await userManager.RemovePasswordAsync(user);
            if (removeResult.Succeeded)
                await userManager.AddPasswordAsync(user, dto.Password);
        }

        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            var errors = result.Errors.ToDictionary(e => e.Code, e => new[] { e.Description });
            throw new ValidationException(errors);
        }

        if (!string.IsNullOrEmpty(dto.Role))
        {
            if (!await roleManager.RoleExistsAsync(dto.Role))
                throw new BadRequestException($"Role '{dto.Role}' does not exist.");

            var currentRoles = await userManager.GetRolesAsync(user);
            await userManager.RemoveFromRolesAsync(user, currentRoles);
            await userManager.AddToRoleAsync(user, dto.Role);
        }

        return await MapToDtoAsync(user);
    }

    public async Task DeleteAsync(string id)
    {
        var user = await userManager.FindByIdAsync(id)
            ?? throw new NotFoundException($"User with id '{id}' was not found.");

        var result = await userManager.DeleteAsync(user);
        if (!result.Succeeded)
        {
            var errors = result.Errors.ToDictionary(e => e.Code, e => new[] { e.Description });
            throw new ValidationException(errors);
        }
    }

    private async Task<UserDto> MapToDtoAsync(User user) => new()
    {
        Id = user.Id,
        Email = user.Email ?? string.Empty,
        FullName = user.FullName,
        PhoneNumber = user.PhoneNumber,
        IsActive = user.IsActive,
        Roles = (await userManager.GetRolesAsync(user)).ToList()
    };
}
