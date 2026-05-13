using System.Linq.Expressions;
using Backend.Application.Interfaces;
using Backend.Domain.Entities;
using Backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Backend.Infrastructure.Repositories;

public class PartsRepository : IPartsRepository
{
    private readonly AppDbContext _context;

    public PartsRepository(AppDbContext context)
    {
        _context = context;
    }

    public IQueryable<Part> FindAll(bool trackChanges = false)
    {
        return trackChanges ? _context.Parts : _context.Parts.AsNoTracking();
    }

    public Task<List<Part>> FindAllAsync(bool trackChanges = false)
    {
        var query = trackChanges ? _context.Parts : _context.Parts.AsNoTracking();
        return query.ToListAsync();
    }

    public IQueryable<Part> FindByCondition(Expression<Func<Part, bool>> expression, bool trackChanges = false)
    {
        return trackChanges 
            ? _context.Parts.Where(expression) 
            : _context.Parts.AsNoTracking().Where(expression);
    }

    public Part? GetById(int id)
    {
        return _context.Parts.Find(id);
    }

    public Task<Part?> GetByIdAsync(int id)
    {
        return _context.Parts.FindAsync(id).AsTask();
    }

    public async Task<IEnumerable<Part>> GetByIdsAsync(IEnumerable<int> ids)
    {
        return await _context.Parts.Where(p => ids.Contains(p.PartId)).ToListAsync();
    }

    public void Create(Part entity)
    {
        _context.Parts.Add(entity);
    }

    public void Update(Part entity)
    {
        _context.Parts.Update(entity);
    }

    public void Delete(Part entity)
    {
        _context.Parts.Remove(entity);
    }

    public Task SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }

    public void AddRange(IEnumerable<Part> entities)
    {
        _context.Parts.AddRange(entities);
    }

    public void DeleteRange(IEnumerable<Part> entities)
    {
        _context.Parts.RemoveRange(entities);
    }
}