using DryCleaning.Contracts.Dtos.Categories;

namespace DryCleaning.Application.Interfaces;

/// <summary>Сервис управления категориями изделий</summary>
public interface ICategoryService
{
    /// <summary>Получить все категории</summary>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Список всех категорий изделий</returns>
    public Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Получить категорию по идентификатору</summary>
    /// <param name="id">Идентификатор категории</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Данные категории или null</returns>
    public Task<CategoryDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Создать новую категорию</summary>
    /// <param name="request">Данные для создания категории</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Созданная категория</returns>
    public Task<CategoryDto> CreateAsync(CategoryCreateUpdateRequest request, CancellationToken cancellationToken = default);

    /// <summary>Обновить существующую категорию</summary>
    /// <param name="id">Идентификатор категории</param>
    /// <param name="request">Новые данные категории</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Обновлённая категория или null</returns>
    public Task<CategoryDto?> UpdateAsync(int id, CategoryCreateUpdateRequest request, CancellationToken cancellationToken = default);

    /// <summary>Удалить категорию</summary>
    /// <param name="id">Идентификатор категории</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>True, если категория удалена</returns>
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}