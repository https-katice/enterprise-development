using DryCleaning.Domain.Entities;
using DryCleaning.Domain.Interfaces;

namespace DryCleaning.Infrastructure.Repositories.InMemory;

/// <summary>Реализация репозитория клиентов в памяти</summary>
/// <param name="store">Единое хранилище данных в памяти</param>
public sealed class InMemoryCustomerRepository(InMemoryDataStore store) : ICustomerRepository
{
    /// <inheritdoc />
    public Task<IReadOnlyList<Customer>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (store.SyncRoot)
        {
            return Task.FromResult<IReadOnlyList<Customer>>([.. store.Customers]);
        }
    }

    /// <inheritdoc />
    public Task<Customer?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (store.SyncRoot)
        {
            return Task.FromResult(store.Customers.FirstOrDefault(c => c.Id == id));
        }
    }

    /// <inheritdoc />
    public Task<Customer> AddAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (store.SyncRoot)
        {
            var created = new Customer
            {
                Id = store.GetNextCustomerId(),
                FullName = customer.FullName,
                PhoneNumber = customer.PhoneNumber
            };

            store.Customers.Add(created);
            return Task.FromResult(created);
        }
    }

    /// <inheritdoc />
    public Task<bool> UpdateAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (store.SyncRoot)
        {
            var index = store.Customers.FindIndex(c => c.Id == customer.Id);
            if (index < 0)
            {
                return Task.FromResult(false);
            }

            store.Customers[index] = customer;
            return Task.FromResult(true);
        }
    }

    /// <inheritdoc />
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (store.SyncRoot)
        {
            if (store.Orders.Any(o => o.Customer.Id == id))
            {
                return Task.FromResult(false);
            }

            var removed = store.Customers.RemoveAll(c => c.Id == id);
            return Task.FromResult(removed > 0);
        }
    }
}