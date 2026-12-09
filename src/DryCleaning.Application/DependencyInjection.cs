using DryCleaning.Application.Interfaces;
using DryCleaning.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace DryCleaning.Application;

/// <summary>Регистрация сервисов прикладного уровня в DI-контейнере</summary>
public static class DependencyInjection
{
    /// <summary>Добавляет сервисы приложения</summary>
    /// <param name="services">Коллекция сервисов DI</param>
    /// <returns>Обновлённая коллекция сервисов</returns>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IItemService, ItemService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IAnalyticsService, AnalyticsService>();

        return services;
    }
}