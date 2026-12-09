using DryCleaning.Application.Interfaces;
using DryCleaning.Contracts.Dtos.Categories;
using DryCleaning.Domain.Entities;
using DryCleaning.Domain.Interfaces;

namespace DryCleaning.Application.Services;

/// <summary>Реализация сервиса управления категориями изделий</summary>
/// <param name="repository">Репозиторий категорий изделий</param>
public sealed class CategoryService(ICategoryRepository repository) : ICategoryService
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var categories = await repository.GetAllAsync(cancellationToken);
        return categories.Select(MapToDto).ToList();
    }

    /// <inheritdoc />
    public async Task<CategoryDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var category = await repository.GetByIdAsync(id, cancellationToken);
        return category is null ? null : MapToDto(category);
    }

    /// <inheritdoc />
    public async Task<CategoryDto> CreateAsync(CategoryCreateUpdateRequest request, CancellationToken cancellationToken = default)
    {
        var entity = new ItemCategory
        {
            Id = 0,
            Name = request.Name.Trim(),
            RecommendedCleaningMethod = request.RecommendedCleaningMethod.Trim(),
            CleaningPrice = request.CleaningPrice
        };

        var created = await repository.AddAsync(entity, cancellationToken);
        return MapToDto(created);
    }

    /// <inheritdoc />
    public async Task<CategoryDto?> UpdateAsync(int id, CategoryCreateUpdateRequest request, CancellationToken cancellationToken = default)
    {
        var entity = new ItemCategory
        {
            Id = id,
            Name = request.Name.Trim(),
            RecommendedCleaningMethod = request.RecommendedCleaningMethod.Trim(),
            CleaningPrice = request.CleaningPrice
        };

        var updated = await repository.UpdateAsync(entity, cancellationToken);
        return updated ? MapToDto(entity) : null;
    }

    /// <inheritdoc />
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default) =>
        repository.DeleteAsync(id, cancellationToken);

    private static CategoryDto MapToDto(ItemCategory category) =>
        new(category.Id, category.Name, category.RecommendedCleaningMethod, category.CleaningPrice);
}