using System.Globalization;
using DryCleaning.Domain.Data;
using DryCleaning.Domain.Entities;
using DryCleaning.Domain.Enums;

namespace DryCleaning.Domain.Tests;

/// <summary>Проверки LINQ-запросов по заказам химчистки</summary>
/// <param name="data">Общий набор данных для тестов</param>
public sealed class OrderQueryTests(DataSeeder data) : IClassFixture<DataSeeder>
{
    /// <summary>Проверяет список заказов в обработке по возрастанию даты приёма</summary>
    [Fact]
    public void FindsInProgressOrdersByReceivedDate()
    {
        var expected = new[] { 1, 11, 8 };

        var actual = data.Orders
            .Where(order => order.Status == OrderStatus.InProgress)
            .OrderBy(order => order.ReceivedOn)
            .ThenBy(order => order.Id)
            .ToList();

        Assert.Equal(expected, actual.Select(order => order.Id).ToList());
    }

    /// <summary>Проверяет пять клиентов с наибольшим числом сданных изделий за период</summary>
    [Fact]
    public void FindsFiveCustomersWithMostItemsInPeriod()
    {
        var startDate = new DateOnly(2026, 11, 1);
        var endDate = new DateOnly(2026, 11, 30);
        var expected = new[] { (1, 4), (2, 3), (3, 2), (4, 2), (5, 2) };

        var actual = data.Orders
            .Where(order => order.ReceivedOn >= startDate && order.ReceivedOn <= endDate)
            .GroupBy(order => order.Customer.Id)
            .Select(group => (Customer: group.First().Customer, ItemCount: group.Count()))
            .OrderByDescending(entry => entry.ItemCount)
            .ThenBy(entry => entry.Customer.Id)
            .Take(5)
            .ToList();

        Assert.Equal(expected, actual.Select(entry => (entry.Customer.Id, entry.ItemCount)).ToList());
    }

    /// <summary>Проверяет список клиентов с максимальным сроком обработки заказа по ФИО</summary>
    [Fact]
    public void FindsCustomersWithLongestOrdersByFullName()
    {
        var nameComparer = StringComparer.Create(CultureInfo.GetCultureInfo("ru-RU"), ignoreCase: true);
        var expected = new[] { 4, 1 };

        var longestProcessingTime = data.Orders.Max(order => order.ProcessingDays);
        var actual = data.Orders
            .Where(order => order.ProcessingDays == longestProcessingTime)
            .Select(order => order.Customer)
            .DistinctBy(customer => customer.Id)
            .OrderBy(customer => customer.FullName, nameComparer)
            .ToList();

        Assert.Equal(expected, actual.Select(customer => customer.Id).ToList());
    }

    /// <summary>Проверяет пятёрки наиболее и наименее популярных категорий за год</summary>
    [Fact]
    public void RanksFiveMostAndLeastPopularCategoriesOverLastYear()
    {
        var reportDate = new DateOnly(2026, 11, 30);
        var yearStart = reportDate.AddYears(-1);
        var expectedMostPopular = new[] { (1, 4), (3, 4), (2, 3), (5, 3), (6, 3) };
        var expectedLeastPopular = new[] { (10, 0), (9, 1), (4, 2), (7, 2), (8, 2) };

        var ordersByCategory = data.Orders
            .Where(order => order.ReceivedOn >= yearStart && order.ReceivedOn <= reportDate)
            .ToLookup(order => order.Item.Category.Id);

        var popularity = data.Categories
            .Select(category => (Category: category, OrderCount: ordersByCategory[category.Id].Count()))
            .ToList();

        var actualMostPopular = popularity
            .OrderByDescending(entry => entry.OrderCount)
            .ThenBy(entry => entry.Category.Id)
            .Take(5)
            .Select(entry => (entry.Category.Id, entry.OrderCount))
            .ToList();

        var actualLeastPopular = popularity
            .OrderBy(entry => entry.OrderCount)
            .ThenBy(entry => entry.Category.Id)
            .Take(5)
            .Select(entry => (entry.Category.Id, entry.OrderCount))
            .ToList();

        Assert.Equal(expectedMostPopular, actualMostPopular);
        Assert.Equal(expectedLeastPopular, actualLeastPopular);
    }

    /// <summary>Проверяет клиента с наибольшей суммой по выполненным заказам за всё время</summary>
    [Fact]
    public void FindsCustomerWithHighestSpending()
    {
        const int expectedCustomerId = 6;
        const decimal expectedTotalSpent = 18850m;

        var highestSpending = data.Orders
            .Where(order => order.Status == OrderStatus.Completed)
            .GroupBy(order => order.Customer.Id)
            .Select(group => (
                Customer: group.First().Customer,
                TotalSpent: group.Sum(order => order.Item.Category.CleaningPrice)))
            .OrderByDescending(entry => entry.TotalSpent)
            .ThenBy(entry => entry.Customer.Id)
            .First();

        Assert.Equal(expectedCustomerId, highestSpending.Customer.Id);
        Assert.Equal(expectedTotalSpent, highestSpending.TotalSpent);
    }
}
