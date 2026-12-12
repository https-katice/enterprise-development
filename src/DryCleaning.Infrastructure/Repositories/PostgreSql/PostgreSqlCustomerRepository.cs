using DryCleaning.Domain.Entities;
using DryCleaning.Domain.Interfaces;
using DryCleaning.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DryCleaning.Infrastructure.Repositories.PostgreSql;

/// <summary>Реализация репозитория клиентов для PostgreSQL</summary>
/// <param name="dbContext">Контекст базы данных</param>
public sealed class PostgreSqlCustomerRepository(DryCleaningDbContext dbContext) : ICustomerRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<Customer>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Customers
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public Task<Customer?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        dbContext.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    /// <inheritdoc />
    public async Task<Customer> AddAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        var created = new Customer
        {
            Id = 0,
            FullName = customer.FullName,
            PhoneNumber = customer.PhoneNumber
        };

        dbContext.Customers.Add(created);
        await dbContext.SaveChangesAsync(cancellationToken);
        return created;
    }

    /// <inheritdoc />
    public async Task<bool> UpdateAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        var affected = await dbContext.Customers
            .Where(c => c.Id == customer.Id)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(c => c.FullName, customer.FullName)
                    .SetProperty(c => c.PhoneNumber, customer.PhoneNumber),
                cancellationToken);

        return affected > 0;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var hasOrders = await dbContext.Orders.AnyAsync(o => o.Customer.Id == id, cancellationToken);
        if (hasOrders)
        {
            return false;
        }

        var affected = await dbContext.Customers
            .Where(c => c.Id == id)
            .ExecuteDeleteAsync(cancellationToken);

        return affected > 0;
    }
}