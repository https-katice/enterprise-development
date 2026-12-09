using DryCleaning.Contracts.Dtos.Analytics;
using DryCleaning.Contracts.Dtos.Customers;
using DryCleaning.Contracts.Dtos.Orders;

namespace DryCleaning.Application.Interfaces;

/// <summary>Сервис аналитических запросов химчистки</summary>
public interface IAnalyticsService
{
    /// <summary>1. Получить заказы в обработке, упорядоченные по дате приёма</summary>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Упорядоченный список заказов в обработке</returns>
    public Task<IReadOnlyList<OrderDto>> GetInProgressOrdersAsync(CancellationToken cancellationToken = default);

    /// <summary>2. Получить топ-5 клиентов с наибольшим числом сданных изделий за период</summary>
    /// <param name="startDate">Начало периода</param>
    /// <param name="endDate">Конец периода</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Топ-5 клиентов с количеством сданных изделий</returns>
    public Task<IReadOnlyList<CustomerItemCountDto>> GetTopFiveCustomersInPeriodAsync(DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken = default);

    /// <summary>3. Получить клиентов, чьи заказы обрабатывались дольше всего, по ФИО</summary>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Список клиентов, упорядоченный по ФИО</returns>
    public Task<IReadOnlyList<CustomerDto>> GetCustomersWithLongestOrdersAsync(CancellationToken cancellationToken = default);

    /// <summary>4. Получить топ-5 наиболее и наименее популярных категорий за последний год</summary>
    /// <param name="asOfDate">Дата отчёта (по умолчанию текущая дата)</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Кортеж со списками самых популярных и наименее популярных категорий</returns>
    public Task<(IReadOnlyList<CategoryPopularityDto> MostPopular, IReadOnlyList<CategoryPopularityDto> LeastPopular)> GetCategoryPopularityOverLastYearAsync(DateOnly? asOfDate = null, CancellationToken cancellationToken = default);

    /// <summary>5. Получить клиента с наибольшей суммой по выполненным заказам за всё время</summary>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Сведения о клиенте и сумме трат или null</returns>
    public Task<CustomerSpendingDto?> GetCustomerWithHighestSpendingAsync(CancellationToken cancellationToken = default);
}