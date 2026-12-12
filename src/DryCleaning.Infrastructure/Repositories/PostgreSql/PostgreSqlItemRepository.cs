using DryCleaning.Domain.Entities;
using DryCleaning.Domain.Interfaces;
using DryCleaning.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DryCleaning.Infrastructure.Repositories.PostgreSql;

/// <summary>Реализация репозитория изделий для PostgreSQL</summary>
/// <param name="dbContext">Контекст базы данных</param>
public sealed class PostgreSqlItemRepository(DryCleaningDbContext dbContext) : IItemRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<Item>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Items
            .AsNoTracking()
            .Include(i => i.Category)
            .OrderBy(i => i.Id)
            .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public Task<Item?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        dbContext.Items
            .AsNoTracking()
            .Include(i => i.Category)
            .FirstOrDefaultAsync(i => i.Id == id, cancellationToken);

    /// <inheritdoc />
    public async Task<Item> AddAsync(Item item, CancellationToken cancellationToken = default)
    {
        var trackedCategory = await dbContext.Categories.FindAsync([item.Category.Id], cancellationToken)
            ?? throw new InvalidOperationException($"Категория с идентификатором {item.Category.Id} не найдена.");

        var created = new Item
        {
            Id = 0,
            Name = item.Name,
            Material = item.Material,
            Category = trackedCategory
        };

        dbContext.Items.Add(created);
        await dbContext.SaveChangesAsync(cancellationToken);
        return created;
    }

    /// <inheritdoc />
    public async Task<bool> UpdateAsync(Item item, CancellationToken cancellationToken = default)
    {
        var existing = await dbContext.Items
            .Include(i => i.Category)
            .FirstOrDefaultAsync(i => i.Id == item.Id, cancellationToken);

        if (existing is null)
        {
            return false;
        }

        var trackedCategory = await dbContext.Categories.FindAsync([item.Category.Id], cancellationToken);
        if (trackedCategory is null)
        {
            return false;
        }

        dbContext.Entry(existing).CurrentValues.SetValues(new
        {
            item.Name,
            item.Material
        });
        dbContext.Entry(existing).Reference(i => i.Category).CurrentValue = trackedCategory;

        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var hasOrders = await dbContext.Orders.AnyAsync(o => o.Item.Id == id, cancellationToken);
        if (hasOrders)
        {
            return false;
        }

        var affected = await dbContext.Items
            .Where(i => i.Id == id)
            .ExecuteDeleteAsync(cancellationToken);

        return affected > 0;
    }
}