using DryCleaning.Domain.Entities;
using DryCleaning.Domain.Interfaces;

namespace DryCleaning.Infrastructure.Repositories.InMemory;

/// <summary>Реализация репозитория изделий в памяти</summary>
/// <param name="store">Единое хранилище данных в памяти</param>
public sealed class InMemoryItemRepository(InMemoryDataStore store) : IItemRepository
{
    /// <inheritdoc />
    public Task<IReadOnlyList<Item>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (store.SyncRoot)
        {
            return Task.FromResult<IReadOnlyList<Item>>([.. store.Items]);
        }
    }

    /// <inheritdoc />
    public Task<Item?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (store.SyncRoot)
        {
            return Task.FromResult(store.Items.FirstOrDefault(i => i.Id == id));
        }
    }

    /// <inheritdoc />
    public Task<Item> AddAsync(Item item, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (store.SyncRoot)
        {
            var created = new Item
            {
                Id = store.GetNextItemId(),
                Name = item.Name,
                Material = item.Material,
                Category = item.Category
            };

            store.Items.Add(created);
            return Task.FromResult(created);
        }
    }

    /// <inheritdoc />
    public Task<bool> UpdateAsync(Item item, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (store.SyncRoot)
        {
            var index = store.Items.FindIndex(i => i.Id == item.Id);
            if (index < 0)
            {
                return Task.FromResult(false);
            }

            store.Items[index] = item;
            return Task.FromResult(true);
        }
    }

    /// <inheritdoc />
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (store.SyncRoot)
        {
            if (store.Orders.Any(o => o.Item.Id == id))
            {
                return Task.FromResult(false);
            }

            var removed = store.Items.RemoveAll(i => i.Id == id);
            return Task.FromResult(removed > 0);
        }
    }
}