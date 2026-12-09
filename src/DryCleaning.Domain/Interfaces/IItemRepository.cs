using DryCleaning.Domain.Entities;

namespace DryCleaning.Domain.Interfaces;

/// <summary>Репозиторий для работы с изделиями</summary>
public interface IItemRepository
{
    /// <summary>Получить все изделия</summary>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Список всех изделий</returns>
    public Task<IReadOnlyList<Item>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Получить изделие по идентификатору</summary>
    /// <param name="id">Идентификатор изделия</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Найденное изделие или null</returns>
    public Task<Item?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Добавить новое изделие</summary>
    /// <param name="item">Добавляемое изделие</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Созданное изделие с присвоенным идентификатором</returns>
    public Task<Item> AddAsync(Item item, CancellationToken cancellationToken = default);

    /// <summary>Обновить существующее изделие</summary>
    /// <param name="item">Обновляемые данные изделия</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>True, если изделие найдено и обновлено</returns>
    public Task<bool> UpdateAsync(Item item, CancellationToken cancellationToken = default);

    /// <summary>Удалить изделие по идентификатору</summary>
    /// <param name="id">Идентификатор изделия</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>True, если изделие найдено и удалено</returns>
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}