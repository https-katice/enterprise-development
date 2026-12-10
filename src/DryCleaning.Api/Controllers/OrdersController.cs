using DryCleaning.Application.Interfaces;
using DryCleaning.Contracts.Dtos.Orders;
using Microsoft.AspNetCore.Mvc;

namespace DryCleaning.Api.Controllers;

/// <summary>Контроллер управления заказами на чистку</summary>
/// <param name="orderService">Сервис управления заказами</param>
[ApiController]
[Route("api/[controller]")]
public sealed class OrdersController(IOrderService orderService) : ControllerBase
{
    /// <summary>Получить список всех заказов</summary>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Список заказов</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<OrderDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<OrderDto>>> GetAll(CancellationToken cancellationToken)
    {
        var orders = await orderService.GetAllAsync(cancellationToken);
        return Ok(orders);
    }

    /// <summary>Получить заказ по идентификатору</summary>
    /// <param name="id">Идентификатор заказа</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Данные заказа или 404</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var order = await orderService.GetByIdAsync(id, cancellationToken);
        return order is null ? NotFound() : Ok(order);
    }

    /// <summary>Оформить новый заказ</summary>
    /// <param name="request">Данные нового заказа</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Созданный заказ или 400, если клиент или изделие не найдены</returns>
    [HttpPost]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<OrderDto>> Create(
        [FromBody] OrderCreateUpdateRequest request,
        CancellationToken cancellationToken)
    {
        var created = await orderService.CreateAsync(request, cancellationToken);
        if (created is null)
        {
            return BadRequest("Указанный клиент или изделие не найдены.");
        }

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Обновить существующий заказ</summary>
    /// <param name="id">Идентификатор заказа</param>
    /// <param name="request">Обновлённые данные заказа</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Обновлённый заказ или 404</returns>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<OrderDto>> Update(
        int id,
        [FromBody] OrderCreateUpdateRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await orderService.UpdateAsync(id, request, cancellationToken);
        return updated is null ? NotFound() : Ok(updated);
    }

    /// <summary>Удалить заказ по идентификатору</summary>
    /// <param name="id">Идентификатор заказа</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>204 при успешном удалении или 404</returns>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await orderService.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}