using DryCleaning.Application.Interfaces;
using DryCleaning.Contracts.Dtos.Items;
using Microsoft.AspNetCore.Mvc;

namespace DryCleaning.Api.Controllers;

/// <summary>Контроллер управления принятыми изделиями</summary>
/// <param name="itemService">Сервис управления изделиями</param>
[ApiController]
[Route("api/[controller]")]
public sealed class ItemsController(IItemService itemService) : ControllerBase
{
    /// <summary>Получить список всех изделий</summary>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Список изделий</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ItemDto>>> GetAll(CancellationToken cancellationToken)
    {
        var items = await itemService.GetAllAsync(cancellationToken);
        return Ok(items);
    }

    /// <summary>Получить изделие по идентификатору</summary>
    /// <param name="id">Идентификатор изделия</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Данные изделия или 404</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ItemDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var item = await itemService.GetByIdAsync(id, cancellationToken);
        return item is null ? NotFound() : Ok(item);
    }

    /// <summary>Добавить новое изделие</summary>
    /// <param name="request">Данные нового изделия</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Созданное изделие или 400, если категория не найдена</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ItemDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ItemDto>> Create(
        [FromBody] ItemCreateUpdateRequest request,
        CancellationToken cancellationToken)
    {
        var created = await itemService.CreateAsync(request, cancellationToken);
        if (created is null)
        {
            return BadRequest($"Категория с идентификатором {request.CategoryId} не найдена.");
        }

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Обновить данные изделия</summary>
    /// <param name="id">Идентификатор изделия</param>
    /// <param name="request">Обновлённые данные изделия</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Обновлённое изделие или 404</returns>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ItemDto>> Update(
        int id,
        [FromBody] ItemCreateUpdateRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await itemService.UpdateAsync(id, request, cancellationToken);
        return updated is null ? NotFound() : Ok(updated);
    }

    /// <summary>Удалить изделие по идентификатору</summary>
    /// <param name="id">Идентификатор изделия</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>204 при успешном удалении или 404</returns>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await itemService.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}