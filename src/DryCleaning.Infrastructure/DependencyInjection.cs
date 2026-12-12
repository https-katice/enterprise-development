using DryCleaning.Domain.Data;
using DryCleaning.Domain.Interfaces;
using DryCleaning.Infrastructure.Repositories.InMemory;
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
}