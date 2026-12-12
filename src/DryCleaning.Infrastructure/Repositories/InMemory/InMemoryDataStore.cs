using DryCleaning.Domain.Data;
using DryCleaning.Domain.Entities;

namespace DryCleaning.Infrastructure.Repositories.InMemory;

/// <summary>Единое хранилище данных химчистки в памяти</summary>
/// <param name="seeder">Начальный набор данных</param>
public sealed class InMemoryDataStore(DataSeeder seeder)
{
    private int _nextCategoryId = seeder.Categories.Count == 0 ? 1 : seeder.Categories.Max(c => c.Id) + 1;
    private int _nextCustomerId = seeder.Customers.Count == 0 ? 1 : seeder.Customers.Max(c => c.Id) + 1;
    private int _nextItemId = seeder.Items.Count == 0 ? 1 : seeder.Items.Max(i => i.Id) + 1;
    private int _nextOrderId = seeder.Orders.Count == 0 ? 1 : seeder.Orders.Max(o => o.Id) + 1;

    /// <summary>Объект синхронизации потоков</summary>
    public Lock SyncRoot { get; } = new();

    /// <summary>Коллекция категорий изделий</summary>
    public List<ItemCategory> Categories { get; } = [.. seeder.Categories];

    /// <summary>Коллекция клиентов</summary>
    public List<Customer> Customers { get; } = [.. seeder.Customers];

    /// <summary>Коллекция изделий</summary>
    public List<Item> Items { get; } = [.. seeder.Items];

    /// <summary>Коллекция заказов</summary>
    public List<Order> Orders { get; } = [.. seeder.Orders];

    /// <summary>Получить следующий идентификатор категории</summary>
    public int GetNextCategoryId() => _nextCategoryId++;

    /// <summary>Получить следующий идентификатор клиента</summary>
    public int GetNextCustomerId() => _nextCustomerId++;

    /// <summary>Получить следующий идентификатор изделия</summary>
    public int GetNextItemId() => _nextItemId++;

    /// <summary>Получить следующий идентификатор заказа</summary>
    public int GetNextOrderId() => _nextOrderId++;
}