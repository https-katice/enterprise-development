using DryCleaning.Domain.Data;
using DryCleaning.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DryCleaning.Infrastructure.Data;

/// <summary>Инициализатор базы данных PostgreSQL</summary>
public static class DbInitializer
{
    /// <summary>Применяет миграции и выполняет первоначальное заполнение пустой базы данных</summary>
    /// <param name="dbContext">Контекст базы данных</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    public static async Task InitializeAsync(
        DryCleaningDbContext dbContext,
        CancellationToken cancellationToken = default)
    {
        await dbContext.Database.MigrateAsync(cancellationToken);

        if (await dbContext.Categories.AnyAsync(cancellationToken))
        {
            return;
        }

        var seeder = new DataSeeder();

        var categoryMap = new Dictionary<int, ItemCategory>();
        foreach (var category in seeder.Categories)
        {
            var entity = new ItemCategory
            {
                Id = 0,
                Name = category.Name,
                RecommendedCleaningMethod = category.RecommendedCleaningMethod,
                CleaningPrice = category.CleaningPrice
            };
            dbContext.Categories.Add(entity);
            categoryMap[category.Id] = entity;
        }

        var customerMap = new Dictionary<int, Customer>();
        foreach (var customer in seeder.Customers)
        {
            var entity = new Customer
            {
                Id = 0,
                FullName = customer.FullName,
                PhoneNumber = customer.PhoneNumber
            };
            dbContext.Customers.Add(entity);
            customerMap[customer.Id] = entity;
        }

        var itemMap = new Dictionary<int, Item>();
        foreach (var item in seeder.Items)
        {
            var entity = new Item
            {
                Id = 0,
                Name = item.Name,
                Material = item.Material,
                Category = categoryMap[item.Category.Id]
            };
            dbContext.Items.Add(entity);
            itemMap[item.Id] = entity;
        }

        foreach (var order in seeder.Orders)
        {
            dbContext.Orders.Add(new Order
            {
                Id = 0,
                Customer = customerMap[order.Customer.Id],
                Item = itemMap[order.Item.Id],
                ReceivedOn = order.ReceivedOn,
                ProcessingDays = order.ProcessingDays,
                Status = order.Status
            });
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
