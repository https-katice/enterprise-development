using DryCleaning.Domain.Entities;

namespace DryCleaning.Domain.Interfaces;

/// <summary>Репозиторий для работы с категориями изделий</summary>
public interface ICategoryRepository
{
    /// <summary>Получить все категории</summary>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Список всех категорий изделий</returns>
    public Task<IReadOnlyList<ItemCategory>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Получить категорию по идентификатору</summary>
    /// <param name="id">Идентификатор категории</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Найденная категория или null</returns>
    public Task<ItemCategory?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Добавить новую категорию</summary>
    /// <param name="category">Добавляемая категория</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Созданная категория с присвоенным идентификатором</returns>
    public Task<ItemCategory> AddAsync(ItemCategory category, CancellationToken cancellationToken = default);

    /// <summary>Обновить существующую категорию</summary>
    /// <param name="category">Обновляемые данные категории</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>True, если категория найдена и обновлена</returns>
    public Task<bool> UpdateAsync(ItemCategory category, CancellationToken cancellationToken = default);

    /// <summary>Удалить категорию по идентификатору</summary>
    /// <param name="id">Идентификатор категории</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>True, если категория найдена и удалена</returns>
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}