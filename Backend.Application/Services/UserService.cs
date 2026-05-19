using Backend.Application.DTOs;
using Backend.Application.Exceptions;
using Backend.Application.Interfaces;
using Backend.Domain.Constants;
using Backend.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Backend.Application.Services;

public class UserService : IUserService
{
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public UserService(UserManager<User> userManager, RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<UserDto> CreateUserAsync(CreateUserDto dto)
    {
        if (!Roles.All.Contains(dto.Role))
            throw new ValidationException(nameof(dto.Role), $"Role must be one of: {string.Join(", ", Roles.All)}.");

        var existing = await _userManager.FindByEmailAsync(dto.Email);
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

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            var errors = result.Errors.ToDictionary(e => e.Code, e => new[] { e.Description });
            throw new ValidationException(errors);
        }

        await _userManager.AddToRoleAsync(user, dto.Role);

        return await MapToDtoAsync(user);
    }

    public async Task<IEnumerable<UserDto>> GetAllAsync()
    {
        var users = await _userManager.Users
            .Include(u => u.Roles)
            .ToListAsync();

        if (users.Count == 0) return [];

        var roleNames = await _roleManager.Roles
            .ToDictionaryAsync(r => r.Id, r => r.Name);

        var dtos = new List<UserDto>(users.Count);
        foreach (var u in users)
        {
            var roles = u.Roles
                .Select(r => roleNames.GetValueOrDefault(r.RoleId, "")!)
                .Where(n => !string.IsNullOrEmpty(n))
                .ToList();
            dtos.Add(await MapToDtoAsync(u, roles));
        }

        return dtos;
    }

    public async Task<UserDto> GetByIdAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id)
            ?? throw new NotFoundException($"User with id '{id}' was not found.");
        return await MapToDtoAsync(user);
    }

    public async Task<UserDto> UpdateAsync(string id, CreateUserDto dto)
    {
        var user = await _userManager.FindByIdAsync(id)
            ?? throw new NotFoundException($"User with id '{id}' was not found.");

        user.FullName = dto.FullName;
        user.PhoneNumber = dto.Phone;

        if (!string.IsNullOrEmpty(dto.Password))
        {
            var removeResult = await _userManager.RemovePasswordAsync(user);
            if (removeResult.Succeeded)
                await _userManager.AddPasswordAsync(user, dto.Password);
        }

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            var errors = result.Errors.ToDictionary(e => e.Code, e => new[] { e.Description });
            throw new ValidationException(errors);
        }

        if (!string.IsNullOrEmpty(dto.Role))
        {
            var currentRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, currentRoles);
            await _userManager.AddToRoleAsync(user, dto.Role);
        }

        return await MapToDtoAsync(user);
    }

    public async Task DeleteAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id)
            ?? throw new NotFoundException($"User with id '{id}' was not found.");

        var result = await _userManager.DeleteAsync(user);
        if (!result.Succeeded)
        {
            var errors = result.Errors.ToDictionary(e => e.Code, e => new[] { e.Description });
            throw new ValidationException(errors);
        }
    }

    private async Task<UserDto> MapToDtoAsync(User user, List<string>? roles = null)
    {
        var rolesList = roles ?? (await _userManager.GetRolesAsync(user)).ToList();
        return new UserDto
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            FullName = user.FullName,
            PhoneNumber = user.PhoneNumber,
            IsActive = user.IsActive,
            Roles = rolesList
        };
    }
}
