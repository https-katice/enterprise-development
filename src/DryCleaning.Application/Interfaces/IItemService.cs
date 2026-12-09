using DryCleaning.Contracts.Dtos.Items;

namespace DryCleaning.Application.Interfaces;

/// <summary>Сервис управления изделиями</summary>
public interface IItemService
{
    /// <summary>Получить все изделия</summary>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Список всех изделий</returns>
    public Task<IReadOnlyList<ItemDto>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Получить изделие по идентификатору</summary>
    /// <param name="id">Идентификатор изделия</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Данные изделия или null</returns>
    public Task<ItemDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Создать новое изделие</summary>
    /// <param name="request">Данные для создания изделия</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Созданное изделие или null, если категория не найдена</returns>
    public Task<ItemDto?> CreateAsync(ItemCreateUpdateRequest request, CancellationToken cancellationToken = default);

    /// <summary>Обновить существующее изделие</summary>
    /// <param name="id">Идентификатор изделия</param>
    /// <param name="request">Новые данные изделия</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Обновлённое изделие или null</returns>
    public Task<ItemDto?> UpdateAsync(int id, ItemCreateUpdateRequest request, CancellationToken cancellationToken = default);

    /// <summary>Удалить изделие</summary>
    /// <param name="id">Идентификатор изделия</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>True, если изделие удалено</returns>
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}