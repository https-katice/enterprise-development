using DryCleaning.Domain.Entities;
using DryCleaning.Domain.Interfaces;

namespace DryCleaning.Infrastructure.Repositories.InMemory;

/// <summary>Реализация репозитория заказов в памяти</summary>
/// <param name="store">Единое хранилище данных в памяти</param>
public sealed class InMemoryOrderRepository(InMemoryDataStore store) : IOrderRepository
{
    /// <inheritdoc />
    public Task<IReadOnlyList<Order>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (store.SyncRoot)
        {
            return Task.FromResult<IReadOnlyList<Order>>([.. store.Orders]);
        }
    }

    /// <inheritdoc />
    public Task<Order?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (store.SyncRoot)
        {
            return Task.FromResult(store.Orders.FirstOrDefault(o => o.Id == id));
        }
    }

    /// <inheritdoc />
    public Task<Order> AddAsync(Order order, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (store.SyncRoot)
        {
            var created = new Order
            {
                Id = store.GetNextOrderId(),
                Customer = order.Customer,
                Item = order.Item,
                ReceivedOn = order.ReceivedOn,
                ProcessingDays = order.ProcessingDays,
                Status = order.Status
            };

            store.Orders.Add(created);
            return Task.FromResult(created);
        }
    }

    /// <inheritdoc />
    public Task<bool> UpdateAsync(Order order, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (store.SyncRoot)
        {
            var index = store.Orders.FindIndex(o => o.Id == order.Id);
            if (index < 0)
            {
                return Task.FromResult(false);
            }

            store.Orders[index] = order;
            return Task.FromResult(true);
        }
    }

    /// <inheritdoc />
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (store.SyncRoot)
        {
            var removed = store.Orders.RemoveAll(o => o.Id == id);
            return Task.FromResult(removed > 0);
        }
    }
}