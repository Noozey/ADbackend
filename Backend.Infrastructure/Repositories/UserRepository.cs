using Backend.Application.Interfaces.Persistence;
using Backend.Domain.Entities;
using Backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Backend.Infrastructure.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly AppDbContext dbContext;

    public UserRepository(AppDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<IReadOnlyCollection<User>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Users
            .Include(user => user.Vehicles)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public Task<User?> GetByIdAsync(int userId, CancellationToken cancellationToken = default) =>
        dbContext.Users
            .Include(user => user.Vehicles)
            .FirstOrDefaultAsync(user => user.UserId == userId, cancellationToken);

    public Task<User?> GetByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default) =>
        dbContext.Users
            .FirstOrDefaultAsync(user => user.Email == normalizedEmail, cancellationToken);

    public Task<bool> ExistsVehicleNumberAsync(
        string normalizedVehicleNumber,
        int? excludedVehicleId = null,
        CancellationToken cancellationToken = default) =>
        dbContext.Vehicles.AnyAsync(
            vehicle => vehicle.VehicleNumber == normalizedVehicleNumber
                && (!excludedVehicleId.HasValue || vehicle.VehicleId != excludedVehicleId.Value),
            cancellationToken);

    public async Task AddAsync(User user, CancellationToken cancellationToken = default)
    {
        await dbContext.Users.AddAsync(user, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(User user, CancellationToken cancellationToken = default)
    {
        dbContext.Users.Update(user);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
