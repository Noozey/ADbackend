using Backend.Application.Interfaces;
using Backend.Domain.Entities;
using Backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Backend.Infrastructure.Repositories;

public class VendorRepository : IVendorRepository
{
    private readonly AppDbContext _context;

    public VendorRepository(AppDbContext context)
    {
        _context = context;
    }

    public IQueryable<Vendor> FindAll(bool trackChanges = false)
    {
        return trackChanges ? _context.Set<Vendor>() : _context.Set<Vendor>().AsNoTracking();
    }

    public Task<List<Vendor>> FindAllAsync(bool trackChanges = false)
    {
        var query = trackChanges ? _context.Set<Vendor>() : _context.Set<Vendor>().AsNoTracking();
        return query.ToListAsync();
    }

    public IQueryable<Vendor> FindByCondition(System.Linq.Expressions.Expression<Func<Vendor, bool>> expression, bool trackChanges = false)
    {
        return trackChanges
            ? _context.Set<Vendor>().Where(expression)
            : _context.Set<Vendor>().AsNoTracking().Where(expression);
    }

    public Vendor? GetById(int id)
    {
        return _context.Set<Vendor>().Find(id);
    }

    public Task<Vendor?> GetByIdAsync(int id)
    {
        return _context.Set<Vendor>().FindAsync(id).AsTask();
    }

    public void Create(Vendor entity)
    {
        _context.Set<Vendor>().Add(entity);
    }

    public void Update(Vendor entity)
    {
        _context.Set<Vendor>().Update(entity);
    }

    public void Delete(Vendor entity)
    {
        _context.Set<Vendor>().Remove(entity);
    }

    public Task SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }

    public void AddRange(IEnumerable<Vendor> entities)
    {
        _context.Set<Vendor>().AddRange(entities);
    }

    public void DeleteRange(IEnumerable<Vendor> entities)
    {
        _context.Set<Vendor>().RemoveRange(entities);
    }
}
