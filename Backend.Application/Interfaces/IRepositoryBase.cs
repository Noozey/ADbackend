using Backend.Domain.Entities;
using System.Linq.Expressions;

namespace Backend.Application.Interfaces;

public interface IRepositoryBase<T>
{
    IQueryable<T> FindAll(bool trackChanges = false);
    Task<List<T>> FindAllAsync(bool trackChanges = false);
    IQueryable<T> FindByCondition(Expression<Func<T, bool>> expression, bool trackChanges = false);
    T? GetById(int id);
    Task<T?> GetByIdAsync(int id);
    void Create(T entity);
    void Update(T entity);
    void Delete(T entity);
    Task SaveChangesAsync();
    void AddRange(IEnumerable<T> entities);
    void DeleteRange(IEnumerable<T> entities);
}

public interface IPartsRepository : IRepositoryBase<Part>
{
}

public interface ICustomerRepository : IRepositoryBase<Customer>
{
    Task<List<Customer>> SearchCustomersAsync(string searchTerm);
    Task<List<Customer>> GetRegularCustomersAsync(int days = 30);
    Task<List<Customer>> GetHighSpendersAsync(decimal minAmount);
    Task<List<Customer>> GetCustomersWithPendingCreditsAsync();
    Task<decimal> GetCustomerTotalSpentAsync(int customerId);
}