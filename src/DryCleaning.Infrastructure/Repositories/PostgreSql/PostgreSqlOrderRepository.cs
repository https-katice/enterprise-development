using DryCleaning.Domain.Entities;
using DryCleaning.Domain.Interfaces;
using DryCleaning.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DryCleaning.Infrastructure.Repositories.PostgreSql;

/// <summary>Реализация репозитория заказов для PostgreSQL</summary>
/// <param name="dbContext">Контекст базы данных</param>
public sealed class PostgreSqlOrderRepository(DryCleaningDbContext dbContext) : IOrderRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<Order>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Orders
            .AsNoTracking()
            .Include(o => o.Customer)
            .Include(o => o.Item)
            .ThenInclude(i => i.Category)
            .OrderBy(o => o.Id)
            .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public Task<Order?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        dbContext.Orders
            .AsNoTracking()
            .Include(o => o.Customer)
            .Include(o => o.Item)
            .ThenInclude(i => i.Category)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

    /// <inheritdoc />
    public async Task<Order> AddAsync(Order order, CancellationToken cancellationToken = default)
    {
        var trackedCustomer = await dbContext.Customers.FindAsync([order.Customer.Id], cancellationToken)
            ?? throw new InvalidOperationException($"Клиент с идентификатором {order.Customer.Id} не найден.");

        var trackedItem = await dbContext.Items
            .Include(i => i.Category)
            .FirstOrDefaultAsync(i => i.Id == order.Item.Id, cancellationToken)
            ?? throw new InvalidOperationException($"Изделие с идентификатором {order.Item.Id} не найдено.");

        var created = new Order
        {
            Id = 0,
            Customer = trackedCustomer,
            Item = trackedItem,
            ReceivedOn = order.ReceivedOn,
            ProcessingDays = order.ProcessingDays,
            Status = order.Status
        };

        dbContext.Orders.Add(created);
        await dbContext.SaveChangesAsync(cancellationToken);
        return created;
    }

    /// <inheritdoc />
    public async Task<bool> UpdateAsync(Order order, CancellationToken cancellationToken = default)
    {
        var existing = await dbContext.Orders
            .Include(o => o.Customer)
            .Include(o => o.Item)
            .FirstOrDefaultAsync(o => o.Id == order.Id, cancellationToken);

        if (existing is null)
        {
            return false;
        }

        var trackedCustomer = await dbContext.Customers.FindAsync([order.Customer.Id], cancellationToken);
        var trackedItem = await dbContext.Items
            .Include(i => i.Category)
            .FirstOrDefaultAsync(i => i.Id == order.Item.Id, cancellationToken);

        if (trackedCustomer is null || trackedItem is null)
        {
            return false;
        }

        dbContext.Entry(existing).CurrentValues.SetValues(new
        {
            order.ReceivedOn,
            order.ProcessingDays,
            order.Status
        });
        dbContext.Entry(existing).Reference(o => o.Customer).CurrentValue = trackedCustomer;
        dbContext.Entry(existing).Reference(o => o.Item).CurrentValue = trackedItem;

        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var affected = await dbContext.Orders
            .Where(o => o.Id == id)
            .ExecuteDeleteAsync(cancellationToken);

        return affected > 0;
    }
}