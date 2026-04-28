using Backend.Application.Common;
using Backend.Application.DTOs.Staff;
using Backend.Application.Interfaces.Persistence;
using Backend.Application.Interfaces.Security;
using Backend.Application.Interfaces.Services;
using Backend.Domain.Entities;
using Backend.Domain.Enums;

namespace Backend.Application.Services;

public sealed class StaffManagementService : IStaffManagementService
{
    private readonly IUserRepository userRepository;
    private readonly IPasswordHasher passwordHasher;

    public StaffManagementService(IUserRepository userRepository, IPasswordHasher passwordHasher)
    {
        this.userRepository = userRepository;
        this.passwordHasher = passwordHasher;
    }

    public async Task<StaffResponse> RegisterStaffAsync(
        RegisterStaffRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateRequired(request.Name, "Staff name is required.");
        var normalizedEmail = NormalizeEmail(request.Email);
        ValidateRequired(request.Phone, "Staff phone number is required.");
        ValidateRequired(request.Password, "Password is required.");
        ValidateRequired(request.JobTitle, "Job title is required.");

        if (request.Role == UserRole.Customer)
        {
            throw new ValidationException("Staff cannot be registered with the customer role.");
        }

        var existingUser = await userRepository.GetByEmailAsync(normalizedEmail, cancellationToken);
        if (existingUser is not null)
        {
            throw new ConflictException("A user with this email already exists.");
        }

        var hashResult = passwordHasher.HashPassword(request.Password.Trim());
        var user = new User
        {
            Name = request.Name.Trim(),
            Email = normalizedEmail,
            Phone = request.Phone.Trim(),
            PasswordHash = hashResult.Hash,
            PasswordSalt = hashResult.Salt,
            Role = request.Role,
            JobTitle = request.JobTitle.Trim(),
            RegistrationSource = RegistrationSource.Staff
        };

        await userRepository.AddAsync(user, cancellationToken);
        return Map(user);
    }

    public async Task<StaffResponse> UpdateStaffRoleAsync(
        UpdateStaffRoleRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.Role == UserRole.Customer)
        {
            throw new ValidationException("Staff role cannot be set to customer.");
        }

        var user = await userRepository.GetByIdAsync(request.StaffId, cancellationToken)
            ?? throw new NotFoundException("Staff member not found.");

        EnsureStaff(user);
        user.Role = request.Role;

        await userRepository.UpdateAsync(user, cancellationToken);
        return Map(user);
    }

    public async Task<IReadOnlyCollection<StaffResponse>> GetAllStaffAsync(CancellationToken cancellationToken = default)
    {
        var users = await userRepository.GetAllAsync(cancellationToken);
        return users
            .Where(user => user.Role != UserRole.Customer)
            .OrderBy(user => user.Name)
            .Select(Map)
            .ToList();
    }

    public async Task<StaffResponse> GetStaffByIdAsync(int staffId, CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByIdAsync(staffId, cancellationToken)
            ?? throw new NotFoundException("Staff member not found.");

        EnsureStaff(user);
        return Map(user);
    }

    private static StaffResponse Map(User user) =>
        new(
            user.UserId,
            user.Name,
            user.Email,
            user.Phone,
            user.JobTitle,
            user.Role,
            user.IsActive,
            user.RegisteredAt);

    private static void EnsureStaff(User user)
    {
        if (user.Role == UserRole.Customer)
        {
            throw new NotFoundException("Staff member not found.");
        }
    }

    private static string NormalizeEmail(string email)
    {
        ValidateRequired(email, "Email is required.");
        return email.Trim().ToLowerInvariant();
    }

    private static void ValidateRequired(string value, string message)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ValidationException(message);
        }
    }
}
