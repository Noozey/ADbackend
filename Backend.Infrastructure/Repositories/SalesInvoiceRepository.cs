using Backend.Application.Interfaces;
using Backend.Domain.Entities;
using Backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Backend.Infrastructure.Repositories;

public class SalesInvoiceRepository : ISalesInvoiceRepository
{
    private readonly AppDbContext _context;

    public SalesInvoiceRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<SalesInvoice> CreateInvoiceAsync(SalesInvoice invoice, List<(SalesItem Item, Part Part)> items)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            // Re-load each part with a row-level lock to prevent race conditions
            var partIds = items.Select(i => i.Part.PartId).ToList();
            var lockedParts = await _context.Parts
                .FromSqlInterpolated($@"SELECT * FROM ""Parts"" WHERE ""PartId"" = ANY({partIds}) FOR UPDATE")
                .ToListAsync();

            var lockedPartsDict = lockedParts.ToDictionary(p => p.PartId);

            // Re-validate stock inside the transaction
            foreach (var (salesItem, _) in items)
            {
                if (!lockedPartsDict.TryGetValue(salesItem.PartId, out var lockedPart))
                    throw new InvalidOperationException($"Part {salesItem.PartId} no longer exists");

                if (lockedPart.StockQuantity < salesItem.Quantity)
                    throw new InvalidOperationException(
                        $"Insufficient stock for '{lockedPart.Name}'. Available: {lockedPart.StockQuantity}, requested: {salesItem.Quantity}");

                lockedPart.StockQuantity -= salesItem.Quantity;
                _context.Parts.Update(lockedPart);
            }

            _context.SalesInvoices.Add(invoice);
            await _context.SaveChangesAsync();

            foreach (var (salesItem, _) in items)
            {
                salesItem.InvoiceId = invoice.InvoiceId;
                _context.SalesItems.Add(salesItem);
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return invoice;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<List<SalesInvoice>> GetAllWithDetailsAsync()
    {
        return await _context.SalesInvoices
            .Include(i => i.Customer)
            .Include(i => i.Staff)
            .Include(i => i.Items)
                .ThenInclude(si => si.Part)
            .OrderByDescending(i => i.SaleDate)
            .ToListAsync();
    }

    public async Task<int> CountAllAsync()
    {
        return await _context.SalesInvoices.CountAsync();
    }

    public async Task<List<SalesInvoice>> GetPagedWithDetailsAsync(int page, int pageSize)
    {
        var skip = (Math.Max(page, 1) - 1) * Math.Clamp(pageSize, 1, 100);
        return await _context.SalesInvoices
            .Include(i => i.Customer)
            .Include(i => i.Staff)
            .Include(i => i.Items)
                .ThenInclude(si => si.Part)
            .OrderByDescending(i => i.SaleDate)
            .Skip(skip)
            .Take(Math.Clamp(pageSize, 1, 100))
            .ToListAsync();
    }

    public async Task<SalesInvoice?> GetByIdWithDetailsAsync(int id)
    {
        return await _context.SalesInvoices
            .Include(i => i.Customer)
            .Include(i => i.Staff)
            .Include(i => i.Items)
                .ThenInclude(si => si.Part)
            .FirstOrDefaultAsync(i => i.InvoiceId == id);
    }

    public async Task<List<SalesInvoice>> GetByCustomerIdWithDetailsAsync(string customerId)
    {
        return await _context.SalesInvoices
            .Include(i => i.Customer)
            .Include(i => i.Staff)
            .Include(i => i.Items)
                .ThenInclude(si => si.Part)
            .Where(i => i.CustomerId == customerId)
            .OrderByDescending(i => i.SaleDate)
            .ToListAsync();
    }

    // IRepositoryBase<T> implementation
    public IQueryable<SalesInvoice> FindAll(bool trackChanges = false)
    {
        return trackChanges ? _context.SalesInvoices : _context.SalesInvoices.AsNoTracking();
    }

    public Task<List<SalesInvoice>> FindAllAsync(bool trackChanges = false)
    {
        var query = trackChanges ? _context.SalesInvoices : _context.SalesInvoices.AsNoTracking();
        return query.ToListAsync();
    }

    public IQueryable<SalesInvoice> FindByCondition(System.Linq.Expressions.Expression<Func<SalesInvoice, bool>> expression, bool trackChanges = false)
    {
        return trackChanges
            ? _context.SalesInvoices.Where(expression)
            : _context.SalesInvoices.AsNoTracking().Where(expression);
    }

    public SalesInvoice? GetById(int id)
    {
        return _context.SalesInvoices.Find(id);
    }

    public Task<SalesInvoice?> GetByIdAsync(int id)
    {
        return _context.SalesInvoices.FindAsync(id).AsTask();
    }

    public void Create(SalesInvoice entity)
    {
        _context.SalesInvoices.Add(entity);
    }

    public void Update(SalesInvoice entity)
    {
        _context.SalesInvoices.Update(entity);
    }

    public void Delete(SalesInvoice entity)
    {
        _context.SalesInvoices.Remove(entity);
    }

    public Task SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }

    public void AddRange(IEnumerable<SalesInvoice> entities)
    {
        _context.SalesInvoices.AddRange(entities);
    }

    public void DeleteRange(IEnumerable<SalesInvoice> entities)
    {
        _context.SalesInvoices.RemoveRange(entities);
    }

}
