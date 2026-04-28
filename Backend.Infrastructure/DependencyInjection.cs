using Backend.Application.Interfaces.Persistence;
using Backend.Application.Interfaces.Security;
using Backend.Application.Interfaces.Services;
using Backend.Application.Services;
using Backend.Infrastructure.Repositories;
using Backend.Infrastructure.Security;
using Microsoft.Extensions.DependencyInjection;

namespace Backend.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IVendorRepository, VendorRepository>();

        services.AddScoped<IStaffManagementService, StaffManagementService>();
        services.AddScoped<IVendorManagementService, VendorManagementService>();
        services.AddScoped<ICustomerManagementService, CustomerManagementService>();

        services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();

        return services;
    }
}
