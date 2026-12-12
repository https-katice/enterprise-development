using DryCleaning.Domain.Entities;
using DryCleaning.Domain.Interfaces;
using DryCleaning.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DryCleaning.Infrastructure.Repositories.PostgreSql;

/// <summary>Реализация репозитория категорий изделий для PostgreSQL</summary>
/// <param name="dbContext">Контекст базы данных</param>
public sealed class PostgreSqlCategoryRepository(DryCleaningDbContext dbContext) : ICategoryRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<ItemCategory>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Categories
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .ToListAsync(cancellationToken);

    /// <inheritdoc />
    public Task<ItemCategory?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        dbContext.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    /// <inheritdoc />
    public async Task<ItemCategory> AddAsync(ItemCategory category, CancellationToken cancellationToken = default)
    {
        var created = new ItemCategory
        {
            Id = 0,
            Name = category.Name,
            RecommendedCleaningMethod = category.RecommendedCleaningMethod,
            CleaningPrice = category.CleaningPrice
        };

        dbContext.Categories.Add(created);
        await dbContext.SaveChangesAsync(cancellationToken);
        return created;
    }

    /// <inheritdoc />
    public async Task<bool> UpdateAsync(ItemCategory category, CancellationToken cancellationToken = default)
    {
        var affected = await dbContext.Categories
            .Where(c => c.Id == category.Id)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(c => c.Name, category.Name)
                    .SetProperty(c => c.RecommendedCleaningMethod, category.RecommendedCleaningMethod)
                    .SetProperty(c => c.CleaningPrice, category.CleaningPrice),
                cancellationToken);

        return affected > 0;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var hasItems = await dbContext.Items.AnyAsync(i => i.Category.Id == id, cancellationToken);
        if (hasItems)
        {
            return false;
        }

        var affected = await dbContext.Categories
            .Where(c => c.Id == id)
            .ExecuteDeleteAsync(cancellationToken);

        return affected > 0;
    }
}