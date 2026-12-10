using DryCleaning.Application.Interfaces;
using DryCleaning.Contracts.Dtos.Analytics;
using DryCleaning.Contracts.Dtos.Customers;
using DryCleaning.Contracts.Dtos.Orders;
using Microsoft.AspNetCore.Mvc;

namespace DryCleaning.Api.Controllers;

/// <summary>Контроллер аналитических отчётов химчистки</summary>
/// <param name="analyticsService">Сервис аналитических запросов</param>
[ApiController]
[Route("api/[controller]")]
public sealed class AnalyticsController(IAnalyticsService analyticsService) : ControllerBase
{
    /// <summary>1. Получить заказы в обработке, упорядоченные по дате приёма</summary>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Список заказов в обработке</returns>
    [HttpGet("in-progress-orders")]
    [ProducesResponseType(typeof(IReadOnlyList<OrderDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<OrderDto>>> GetInProgressOrders(CancellationToken cancellationToken)
    {
        var orders = await analyticsService.GetInProgressOrdersAsync(cancellationToken);
        return Ok(orders);
    }

    /// <summary>2. Получить топ-5 клиентов с наибольшим числом сданных изделий за период</summary>
    /// <param name="startDate">Дата начала периода (например, 2026-11-01)</param>
    /// <param name="endDate">Дата окончания периода (например, 2026-11-30)</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Топ-5 клиентов за период</returns>
    [HttpGet("top-customers")]
    [ProducesResponseType(typeof(IReadOnlyList<CustomerItemCountDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<CustomerItemCountDto>>> GetTopCustomersInPeriod(
        [FromQuery] DateOnly startDate,
        [FromQuery] DateOnly endDate,
        CancellationToken cancellationToken)
    {
        if (startDate > endDate)
        {
            return BadRequest("Дата начала периода не может быть больше даты окончания.");
        }

        var topCustomers = await analyticsService.GetTopFiveCustomersInPeriodAsync(startDate, endDate, cancellationToken);
        return Ok(topCustomers);
    }

    /// <summary>3. Получить клиентов с максимальным сроком обработки заказа, упорядоченных по ФИО</summary>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Список клиентов с самым долгим сроком обработки</returns>
    [HttpGet("longest-orders-customers")]
    [ProducesResponseType(typeof(IReadOnlyList<CustomerDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CustomerDto>>> GetCustomersWithLongestOrders(CancellationToken cancellationToken)
    {
        var customers = await analyticsService.GetCustomersWithLongestOrdersAsync(cancellationToken);
        return Ok(customers);
    }

    /// <summary>4. Получить топ-5 наиболее и наименее популярных категорий за последний год</summary>
    /// <param name="asOfDate">Опорная дата отчёта (по умолчанию текущая дата, для проверки датасида можно указать 2026-11-30)</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Списки наиболее и наименее популярных категорий</returns>
    [HttpGet("category-popularity")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCategoryPopularity(
        [FromQuery] DateOnly? asOfDate,
        CancellationToken cancellationToken)
    {
        var (mostPopular, leastPopular) = await analyticsService.GetCategoryPopularityOverLastYearAsync(asOfDate, cancellationToken);
        return Ok(new { MostPopular = mostPopular, LeastPopular = leastPopular });
    }

    /// <summary>5. Получить клиента с наибольшей суммой по выполненным заказам за всё время</summary>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Сведения о клиенте с наибольшей суммой расходов или 404</returns>
    [HttpGet("top-spender")]
    [ProducesResponseType(typeof(CustomerSpendingDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CustomerSpendingDto>> GetTopSpender(CancellationToken cancellationToken)
    {
        var spender = await analyticsService.GetCustomerWithHighestSpendingAsync(cancellationToken);
        return spender is null ? NotFound() : Ok(spender);
    }
}