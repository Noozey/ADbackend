using Backend.Application.Interfaces;
using Backend.Domain.Entities;
using Backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Backend.Infrastructure.Repositories;

public class AppointmentRepository : IAppointmentRepository
{
    private readonly AppDbContext _context;

    public AppointmentRepository(AppDbContext context)
    {
        _context = context;
    }

    public IQueryable<Appointment> FindAll(bool trackChanges = false)
    {
        return trackChanges ? _context.Set<Appointment>() : _context.Set<Appointment>().AsNoTracking();
    }

    public Task<List<Appointment>> FindAllAsync(bool trackChanges = false)
    {
        var query = trackChanges ? _context.Set<Appointment>() : _context.Set<Appointment>().AsNoTracking();
        return query.ToListAsync();
    }

    public IQueryable<Appointment> FindByCondition(System.Linq.Expressions.Expression<Func<Appointment, bool>> expression, bool trackChanges = false)
    {
        return trackChanges
            ? _context.Set<Appointment>().Where(expression)
            : _context.Set<Appointment>().AsNoTracking().Where(expression);
    }

    public Appointment? GetById(int id)
    {
        return _context.Set<Appointment>().Find(id);
    }

    public Task<Appointment?> GetByIdAsync(int id)
    {
        return _context.Set<Appointment>().FindAsync(id).AsTask();
    }

    public async Task<List<Appointment>> GetByCustomerIdAsync(string customerId)
    {
        return await _context.Set<Appointment>()
            .Include(a => a.Vehicle)
            .Where(a => a.CustomerId == customerId)
            .OrderByDescending(a => a.AppointmentDate)
            .ToListAsync();
    }

    public async Task<List<Appointment>> GetAllWithDetailsAsync()
    {
        return await _context.Set<Appointment>()
            .Include(a => a.Customer)
            .Include(a => a.Vehicle)
            .OrderByDescending(a => a.AppointmentDate)
            .ToListAsync();
    }

    public async Task<Appointment?> GetByIdWithDetailsAsync(int id)
    {
        return await _context.Set<Appointment>()
            .Include(a => a.Customer)
            .Include(a => a.Vehicle)
            .FirstOrDefaultAsync(a => a.AppointmentId == id);
    }

    public void Create(Appointment entity)
    {
        _context.Set<Appointment>().Add(entity);
    }

    public void Update(Appointment entity)
    {
        _context.Set<Appointment>().Update(entity);
    }

    public void Delete(Appointment entity)
    {
        _context.Set<Appointment>().Remove(entity);
    }

    public Task SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }

    public void AddRange(IEnumerable<Appointment> entities)
    {
        _context.Set<Appointment>().AddRange(entities);
    }

    public void DeleteRange(IEnumerable<Appointment> entities)
    {
        _context.Set<Appointment>().RemoveRange(entities);
    }
}
