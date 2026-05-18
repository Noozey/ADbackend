using Backend.Application.Interfaces;
using Backend.Domain.Entities;
using Backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Backend.Infrastructure.Repositories;

public class VehicleRepository : IVehicleRepository
{
    private readonly AppDbContext _context;

    public VehicleRepository(AppDbContext context)
    {
        _context = context;
    }

    public IQueryable<Vehicle> FindAll(bool trackChanges = false)
    {
        return trackChanges ? _context.Set<Vehicle>() : _context.Set<Vehicle>().AsNoTracking();
    }

    public Task<List<Vehicle>> FindAllAsync(bool trackChanges = false)
    {
        var query = trackChanges ? _context.Set<Vehicle>() : _context.Set<Vehicle>().AsNoTracking();
        return query.ToListAsync();
    }

    public IQueryable<Vehicle> FindByCondition(System.Linq.Expressions.Expression<Func<Vehicle, bool>> expression, bool trackChanges = false)
    {
        return trackChanges
            ? _context.Set<Vehicle>().Where(expression)
            : _context.Set<Vehicle>().AsNoTracking().Where(expression);
    }

    public Vehicle? GetById(int id)
    {
        return _context.Set<Vehicle>().Find(id);
    }

    public Task<Vehicle?> GetByIdAsync(int id)
    {
        return _context.Set<Vehicle>().FindAsync(id).AsTask();
    }

    public async Task<List<Vehicle>> GetByCustomerIdAsync(string customerId)
    {
        return await _context.Set<Vehicle>()
            .Where(v => v.CustomerId == customerId)
            .OrderBy(v => v.VehicleNumber)
            .ToListAsync();
    }

    public void Create(Vehicle entity)
    {
        _context.Set<Vehicle>().Add(entity);
    }

    public void Update(Vehicle entity)
    {
        _context.Set<Vehicle>().Update(entity);
    }

    public void Delete(Vehicle entity)
    {
        _context.Set<Vehicle>().Remove(entity);
    }

    public Task SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }

    public void AddRange(IEnumerable<Vehicle> entities)
    {
        _context.Set<Vehicle>().AddRange(entities);
    }

    public void DeleteRange(IEnumerable<Vehicle> entities)
    {
        _context.Set<Vehicle>().RemoveRange(entities);
    }
}
