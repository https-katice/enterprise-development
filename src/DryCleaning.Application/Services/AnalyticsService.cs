using System.Globalization;
using DryCleaning.Application.Interfaces;
using DryCleaning.Contracts.Dtos.Analytics;
using DryCleaning.Contracts.Dtos.Customers;
using DryCleaning.Contracts.Dtos.Orders;
using DryCleaning.Domain.Enums;
using DryCleaning.Domain.Interfaces;

namespace DryCleaning.Application.Services;

/// <summary>Реализация сервиса аналитических запросов</summary>
/// <param name="orderRepository">Репозиторий заказов</param>
/// <param name="categoryRepository">Репозиторий категорий изделий</param>
public sealed class AnalyticsService(
    IOrderRepository orderRepository,
    ICategoryRepository categoryRepository) : IAnalyticsService
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<OrderDto>> GetInProgressOrdersAsync(CancellationToken cancellationToken = default)
    {
        var orders = await orderRepository.GetAllAsync(cancellationToken);

        return orders
            .Where(order => order.Status == OrderStatus.InProgress)
            .OrderBy(order => order.ReceivedOn)
            .ThenBy(order => order.Id)
            .Select(order => new OrderDto(
                order.Id,
                order.Customer.Id,
                order.Customer.FullName,
                order.Item.Id,
                order.Item.Name,
                order.ReceivedOn,
                order.ProcessingDays,
                order.Status))
            .ToList();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<CustomerItemCountDto>> GetTopFiveCustomersInPeriodAsync(
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken = default)
    {
        var orders = await orderRepository.GetAllAsync(cancellationToken);

        return orders
            .Where(order => order.ReceivedOn >= startDate && order.ReceivedOn <= endDate)
            .GroupBy(order => order.Customer.Id)
            .Select(group =>
            {
                var customer = group.First().Customer;
                return new CustomerItemCountDto(customer.Id, customer.FullName, group.Count());
            })
            .OrderByDescending(entry => entry.ItemCount)
            .ThenBy(entry => entry.CustomerId)
            .Take(5)
            .ToList();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<CustomerDto>> GetCustomersWithLongestOrdersAsync(CancellationToken cancellationToken = default)
    {
        var orders = await orderRepository.GetAllAsync(cancellationToken);
        if (orders.Count == 0)
        {
            return [];
        }

        var longestProcessingTime = orders.Max(order => order.ProcessingDays);
        var nameComparer = StringComparer.Create(CultureInfo.GetCultureInfo("ru-RU"), ignoreCase: true);

        return orders
            .Where(order => order.ProcessingDays == longestProcessingTime)
            .Select(order => order.Customer)
            .DistinctBy(customer => customer.Id)
            .OrderBy(customer => customer.FullName, nameComparer)
            .Select(customer => new CustomerDto(customer.Id, customer.FullName, customer.PhoneNumber))
            .ToList();
    }

    /// <inheritdoc />
    public async Task<(IReadOnlyList<CategoryPopularityDto> MostPopular, IReadOnlyList<CategoryPopularityDto> LeastPopular)>
        GetCategoryPopularityOverLastYearAsync(DateOnly? asOfDate = null, CancellationToken cancellationToken = default)
    {
        var orders = await orderRepository.GetAllAsync(cancellationToken);
        var categories = await categoryRepository.GetAllAsync(cancellationToken);

        var reportDate = asOfDate ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var yearStart = reportDate.AddYears(-1);

        var ordersByCategory = orders
            .Where(order => order.ReceivedOn >= yearStart && order.ReceivedOn <= reportDate)
            .ToLookup(order => order.Item.Category.Id);

        var popularity = categories
            .Select(category => new CategoryPopularityDto(
                category.Id,
                category.Name,
                ordersByCategory[category.Id].Count()))
            .ToList();

        var mostPopular = popularity
            .OrderByDescending(entry => entry.OrderCount)
            .ThenBy(entry => entry.CategoryId)
            .Take(5)
            .ToList();

        var leastPopular = popularity
            .OrderBy(entry => entry.OrderCount)
            .ThenBy(entry => entry.CategoryId)
            .Take(5)
            .ToList();

        return (mostPopular, leastPopular);
    }

    /// <inheritdoc />
    public async Task<CustomerSpendingDto?> GetCustomerWithHighestSpendingAsync(CancellationToken cancellationToken = default)
    {
        var orders = await orderRepository.GetAllAsync(cancellationToken);

        return orders
            .Where(order => order.Status == OrderStatus.Completed)
            .GroupBy(order => order.Customer.Id)
            .Select(group =>
            {
                var customer = group.First().Customer;
                var totalSpent = group.Sum(order => order.Item.Category.CleaningPrice);
                return new CustomerSpendingDto(customer.Id, customer.FullName, totalSpent);
            })
            .OrderByDescending(entry => entry.TotalSpent)
            .ThenBy(entry => entry.CustomerId)
            .FirstOrDefault();
    }
}