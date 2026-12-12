using DryCleaning.Domain.Entities;
using DryCleaning.Domain.Interfaces;

namespace DryCleaning.Infrastructure.Repositories.InMemory;

/// <summary>Реализация репозитория категорий изделий в памяти</summary>
/// <param name="store">Единое хранилище данных в памяти</param>
public sealed class InMemoryCategoryRepository(InMemoryDataStore store) : ICategoryRepository
{
    /// <inheritdoc />
    public Task<IReadOnlyList<ItemCategory>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (store.SyncRoot)
        {
            return Task.FromResult<IReadOnlyList<ItemCategory>>([.. store.Categories]);
        }
    }

    /// <inheritdoc />
    public Task<ItemCategory?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (store.SyncRoot)
        {
            return Task.FromResult(store.Categories.FirstOrDefault(c => c.Id == id));
        }
    }

    /// <inheritdoc />
    public Task<ItemCategory> AddAsync(ItemCategory category, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (store.SyncRoot)
        {
            var created = new ItemCategory
            {
                Id = store.GetNextCategoryId(),
                Name = category.Name,
                RecommendedCleaningMethod = category.RecommendedCleaningMethod,
                CleaningPrice = category.CleaningPrice
            };

            store.Categories.Add(created);
            return Task.FromResult(created);
        }
    }

    /// <inheritdoc />
    public Task<bool> UpdateAsync(ItemCategory category, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (store.SyncRoot)
        {
            var index = store.Categories.FindIndex(c => c.Id == category.Id);
            if (index < 0)
            {
                return Task.FromResult(false);
            }

            store.Categories[index] = category;
            return Task.FromResult(true);
        }
    }

    /// <inheritdoc />
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (store.SyncRoot)
        {
            if (store.Items.Any(i => i.Category.Id == id))
            {
                return Task.FromResult(false);
            }

            var removed = store.Categories.RemoveAll(c => c.Id == id);
            return Task.FromResult(removed > 0);
        }
    }
}