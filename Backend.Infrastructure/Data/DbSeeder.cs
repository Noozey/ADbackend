using Backend.Domain.Constants;
using Backend.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Backend.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<User>>();
        var context = services.GetRequiredService<AppDbContext>();

        // Seed roles
        foreach (var role in Roles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // Seed identity users
        await EnsureUserAsync(userManager, "admin@example.com", "Admin User", "Admin#12345", Roles.Admin);
        await EnsureUserAsync(userManager, "staff@example.com", "Staff User", "Staff#12345", Roles.Staff);
        await EnsureUserAsync(userManager, "customer@example.com", "Customer User", "Customer#12345", Roles.Customer);

        // Seed customer records (non-Identity entity for sales)
        if (!context.Customers.Any())
        {
            context.Customers.AddRange(
                new Customer { Name = "Alice Johnson", Email = "alice@example.com", Phone = "555-0101", Address = "123 Oak St" },
                new Customer { Name = "Bob Williams", Email = "bob@example.com", Phone = "555-0102", Address = "456 Elm St" },
                new Customer { Name = "Carol Martinez", Email = "carol@example.com", Phone = "555-0103", Address = "789 Pine St" }
            );
        }

        // Seed parts with stock
        if (!context.Parts.Any())
        {
            context.Parts.AddRange(
                new Part { Name = "Engine Oil 5W-30", Price = 29.99m, StockQuantity = 50, Category = "Oil", PartNumber = "OIL-5W30" },
                new Part { Name = "Oil Filter", Price = 12.50m, StockQuantity = 100, Category = "Filter", PartNumber = "FLT-001" },
                new Part { Name = "Brake Pad Set (Front)", Price = 45.00m, StockQuantity = 30, Category = "BrakePad", PartNumber = "BRK-F001" },
                new Part { Name = "Battery 12V", Price = 89.99m, StockQuantity = 20, Category = "Battery", PartNumber = "BAT-12V" },
                new Part { Name = "Spark Plug (Pack of 4)", Price = 18.00m, StockQuantity = 60, Category = "SparkPlug", PartNumber = "SPK-P4" },
                new Part { Name = "All-Season Tire 205/55R16", Price = 120.00m, StockQuantity = 15, Category = "Tire", PartNumber = "TRE-20555" }
            );
        }

        await context.SaveChangesAsync();
    }

    private static async Task EnsureUserAsync(
        UserManager<User> userManager,
        string email,
        string fullName,
        string password,
        string role)
    {
        var existing = await userManager.FindByEmailAsync(email);
        if (existing is not null) return;

        var user = new User
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FullName = fullName,
            IsActive = true
        };

        var result = await userManager.CreateAsync(user, password);
        if (result.Succeeded)
            await userManager.AddToRoleAsync(user, role);
    }
}
