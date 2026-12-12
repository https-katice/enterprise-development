using DryCleaning.Domain.Data;
using DryCleaning.Domain.Interfaces;
using DryCleaning.Infrastructure.Data;
using DryCleaning.Infrastructure.Repositories.InMemory;
using DryCleaning.Infrastructure.Repositories.PostgreSql;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DryCleaning.Infrastructure;

/// <summary>Регистрация компонентов слоя инфраструктуры в DI-контейнере</summary>
public static class DependencyInjection
{
    /// <summary>Добавляет репозитории для хранения данных в памяти</summary>
    /// <param name="services">Коллекция сервисов DI</param>
    /// <returns>Обновлённая коллекция сервисов</returns>
    public static IServiceCollection AddInMemoryInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<DataSeeder>();
        services.AddSingleton<InMemoryDataStore>();

        services.AddSingleton<ICustomerRepository, InMemoryCustomerRepository>();
        services.AddSingleton<ICategoryRepository, InMemoryCategoryRepository>();
        services.AddSingleton<IItemRepository, InMemoryItemRepository>();
        services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();

        return services;
    }

    /// <summary>Добавляет контекст базы данных PostgreSQL и EF-репозитории</summary>
    /// <param name="services">Коллекция сервисов DI</param>
    /// <param name="connectionString">Строка подключения к PostgreSQL</param>
    /// <returns>Обновлённая коллекция сервисов</returns>
    public static IServiceCollection AddPostgresInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<DryCleaningDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<ICustomerRepository, PostgreSqlCustomerRepository>();
        services.AddScoped<ICategoryRepository, PostgreSqlCategoryRepository>();
        services.AddScoped<IItemRepository, PostgreSqlItemRepository>();
        services.AddScoped<IOrderRepository, PostgreSqlOrderRepository>();

        return services;
    }
}