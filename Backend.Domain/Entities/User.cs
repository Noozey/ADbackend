using System.ComponentModel.DataAnnotations;
using Backend.Domain.Enums;

namespace Backend.Domain.Entities;

public class User
{
    [Key]
    public int UserId { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string PasswordSalt { get; set; } = string.Empty;

    public UserRole Role { get; set; } = UserRole.Customer;

    public string? JobTitle { get; set; }

    public string? Phone { get; set; }

    public string? Address { get; set; }

    public bool IsActive { get; set; } = true;

    public RegistrationSource RegistrationSource { get; set; } = RegistrationSource.Staff;

    public int? RegisteredByStaffId { get; set; }

    public User? RegisteredByStaff { get; set; }

    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;

    public ICollection<User> RegisteredCustomers { get; set; } = new List<User>();

    public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
}
