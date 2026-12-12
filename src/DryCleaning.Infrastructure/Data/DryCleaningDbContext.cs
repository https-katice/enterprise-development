using DryCleaning.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace DryCleaning.Infrastructure.Data;

/// <summary>Контекст базы данных химчистки</summary>
/// <param name="options">Параметры конфигурации DbContext</param>
public sealed class DryCleaningDbContext(DbContextOptions<DryCleaningDbContext> options) : DbContext(options)
{
    /// <summary>Таблица категорий изделий</summary>
    public DbSet<ItemCategory> Categories => Set<ItemCategory>();

    /// <summary>Таблица клиентов</summary>
    public DbSet<Customer> Customers => Set<Customer>();

    /// <summary>Таблица изделий</summary>
    public DbSet<Item> Items => Set<Item>();

    /// <summary>Таблица заказов</summary>
    public DbSet<Order> Orders => Set<Order>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DryCleaningDbContext).Assembly);
    }
}