using Backend.Application.DTOs;
using Backend.Application.Interfaces;
using Backend.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Backend.Application.Services;

public class ProfileService<TUser>(UserManager<TUser> userManager) : IProfileService
    where TUser : User
{
    public async Task<ProfileResponseDto> GetProfileAsync(string userId)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
            return Fail("User not found.");

        return new ProfileResponseDto
        {
            Success = true,
            UserId = user.Id,
            Email = user.Email ?? string.Empty,
            PhoneNumber = user.PhoneNumber,
            FullName = user.FullName,
        };
    }

    public async Task<ProfileResponseDto> UpdateNameAsync(string userId, UpdateNameDto dto)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null) return Fail("User not found.");

        if (user is User appUser)
            appUser.FullName = dto.FullName;

        var result = await userManager.UpdateAsync(user);
        return result.Succeeded ? Ok(user, "Name updated successfully.") : Fail(result);
    }

    private static ProfileResponseDto Ok(TUser user, string message)
    {
        var appUser = user as User;
        return new ProfileResponseDto
        {
            Success = true,
            Message = message,
            UserId = user.Id,
            FullName = appUser?.FullName ?? string.Empty,
            Email = user.Email ?? string.Empty,
            PhoneNumber = user.PhoneNumber,
        };
    }

    public async Task<ProfileResponseDto> UpdateEmailAsync(string userId, UpdateEmailDto dto)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null) return Fail("User not found.");

        var passwordValid = await userManager.CheckPasswordAsync(user, dto.CurrentPassword);
        if (!passwordValid) return Fail("Current password is incorrect.");

        var existing = await userManager.FindByEmailAsync(dto.NewEmail);
        if (existing is not null && existing.Id != userId)
            return Fail("Email already in use.");

        var token = await userManager.GenerateChangeEmailTokenAsync(user, dto.NewEmail);
        var result = await userManager.ChangeEmailAsync(user, dto.NewEmail, token);

        if (!result.Succeeded) return Fail(result);

        user.UserName = dto.NewEmail;
        await userManager.UpdateAsync(user);

        return Ok(user, "Email updated successfully.");
    }

    public async Task<ProfileResponseDto> UpdatePasswordAsync(string userId, UpdatePasswordDto dto)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null) return Fail("User not found.");

        var result = await userManager.ChangePasswordAsync(
            user, dto.CurrentPassword, dto.NewPassword);

        return result.Succeeded
            ? Ok(user, "Password updated successfully.")
            : Fail(result);
    }

    public async Task<ProfileResponseDto> UpdatePhoneAsync(string userId, UpdatePhoneDto dto)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null) return Fail("User not found.");

        var token = await userManager.GenerateChangePhoneNumberTokenAsync(user, dto.PhoneNumber);
        var result = await userManager.ChangePhoneNumberAsync(user, dto.PhoneNumber, token);

        return result.Succeeded
            ? Ok(user, "Phone number updated successfully.")
            : Fail(result);
    }


    private static ProfileResponseDto Fail(string message) => new()
    {
        Success = false,
        Message = message,
    };

    private static ProfileResponseDto Fail(IdentityResult result) => new()
    {
        Success = false,
        Message = string.Join(" ", result.Errors.Select(e => e.Description)),
    };
}
