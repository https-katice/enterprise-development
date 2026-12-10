using DryCleaning.Application.Interfaces;
using DryCleaning.Contracts.Dtos.Customers;
using Microsoft.AspNetCore.Mvc;

namespace DryCleaning.Api.Controllers;

/// <summary>Контроллер управления клиентами химчистки</summary>
/// <param name="customerService">Сервис управления клиентами</param>
[ApiController]
[Route("api/[controller]")]
public sealed class CustomersController(ICustomerService customerService) : ControllerBase
{
    /// <summary>Получить список всех клиентов</summary>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Список клиентов</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CustomerDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CustomerDto>>> GetAll(CancellationToken cancellationToken)
    {
        var customers = await customerService.GetAllAsync(cancellationToken);
        return Ok(customers);
    }

    /// <summary>Получить клиента по идентификатору</summary>
    /// <param name="id">Идентификатор клиента</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Данные клиента или 404</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CustomerDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CustomerDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var customer = await customerService.GetByIdAsync(id, cancellationToken);
        return customer is null ? NotFound() : Ok(customer);
    }

    /// <summary>Зарегистрировать нового клиента</summary>
    /// <param name="request">Данные нового клиента</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Созданный клиент</returns>
    [HttpPost]
    [ProducesResponseType(typeof(CustomerDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CustomerDto>> Create(
        [FromBody] CustomerCreateUpdateRequest request,
        CancellationToken cancellationToken)
    {
        var created = await customerService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Обновить данные клиента</summary>
    /// <param name="id">Идентификатор клиента</param>
    /// <param name="request">Обновлённые данные клиента</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Обновлённый клиент или 404</returns>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(CustomerDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CustomerDto>> Update(
        int id,
        [FromBody] CustomerCreateUpdateRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await customerService.UpdateAsync(id, request, cancellationToken);
        return updated is null ? NotFound() : Ok(updated);
    }

    /// <summary>Удалить клиента по идентификатору</summary>
    /// <param name="id">Идентификатор клиента</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>204 при успешном удалении или 404</returns>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await customerService.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}