using Backend.Application.DTOs;

namespace Backend.Application.Interfaces;

public interface IProfileService
{
    Task<ProfileResponseDto> GetProfileAsync(string userId);
    Task<ProfileResponseDto> UpdateNameAsync(string userId, UpdateNameDto dto);
    Task<ProfileResponseDto> UpdateEmailAsync(string userId, UpdateEmailDto dto);
    Task<ProfileResponseDto> UpdatePasswordAsync(string userId, UpdatePasswordDto dto);
    Task<ProfileResponseDto> UpdatePhoneAsync(string userId, UpdatePhoneDto dto);
}
