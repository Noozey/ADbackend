using System.Linq.Expressions;
using Backend.Application.Interfaces;
using Backend.Domain.Entities;
using Backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Backend.Infrastructure.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly AppDbContext _context;

    public CustomerRepository(AppDbContext context)
    {
        _context = context;
    }

    public IQueryable<Customer> FindAll(bool trackChanges = false)
    {
        return trackChanges ? _context.Customers : _context.Customers.AsNoTracking();
    }

    public Task<List<Customer>> FindAllAsync(bool trackChanges = false)
    {
        var query = trackChanges ? _context.Customers : _context.Customers.AsNoTracking();
        return query.ToListAsync();
    }

    public IQueryable<Customer> FindByCondition(Expression<Func<Customer, bool>> expression, bool trackChanges = false)
    {
        return trackChanges 
            ? _context.Customers.Where(expression) 
            : _context.Customers.AsNoTracking().Where(expression);
    }

    public Customer? GetById(int id)
    {
        return _context.Customers.Find(id);
    }

    public Task<Customer?> GetByIdAsync(int id)
    {
        return _context.Customers.FindAsync(id).AsTask();
    }

    public void Create(Customer entity)
    {
        _context.Customers.Add(entity);
    }

    public void Update(Customer entity)
    {
        _context.Customers.Update(entity);
    }

    public void Delete(Customer entity)
    {
        _context.Customers.Remove(entity);
    }

    public Task SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }

    public void AddRange(IEnumerable<Customer> entities)
    {
        _context.Customers.AddRange(entities);
    }

    public void DeleteRange(IEnumerable<Customer> entities)
    {
        _context.Customers.RemoveRange(entities);
    }

    public Task<List<Customer>> SearchCustomersAsync(string searchTerm)
    {
        return _context.Customers
            .Where(c => c.Name.Contains(searchTerm) || (c.Email ?? string.Empty).Contains(searchTerm))
            .ToListAsync();
    }

    public Task<List<Customer>> GetRegularCustomersAsync(int days = 30)
    {
        var cutoff = DateTime.UtcNow.AddDays(-days);
        return _context.Customers
            .Where(c => c.RegisteredAt >= cutoff)
            .ToListAsync();
    }

    public Task<List<Customer>> GetHighSpendersAsync(decimal minAmount)
    {
        return _context.Customers.ToListAsync();
    }

    public Task<List<Customer>> GetCustomersWithPendingCreditsAsync()
    {
        return Task.FromResult(new List<Customer>());
    }

    public Task<decimal> GetCustomerTotalSpentAsync(int customerId)
    {
        return Task.FromResult(0m);
    }
}