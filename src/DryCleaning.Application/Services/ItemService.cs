using DryCleaning.Application.Interfaces;
using DryCleaning.Contracts.Dtos.Items;
using DryCleaning.Domain.Entities;
using DryCleaning.Domain.Interfaces;

namespace DryCleaning.Application.Services;

/// <summary>Реализация сервиса управления изделиями</summary>
/// <param name="itemRepository">Репозиторий изделий</param>
/// <param name="categoryRepository">Репозиторий категорий изделий</param>
public sealed class ItemService(
    IItemRepository itemRepository,
    ICategoryRepository categoryRepository) : IItemService
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<ItemDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var items = await itemRepository.GetAllAsync(cancellationToken);
        return items.Select(MapToDto).ToList();
    }

    /// <inheritdoc />
    public async Task<ItemDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = await itemRepository.GetByIdAsync(id, cancellationToken);
        return item is null ? null : MapToDto(item);
    }

    /// <inheritdoc />
    public async Task<ItemDto?> CreateAsync(ItemCreateUpdateRequest request, CancellationToken cancellationToken = default)
    {
        var category = await categoryRepository.GetByIdAsync(request.CategoryId, cancellationToken);
        if (category is null)
        {
            return null;
        }

        var entity = new Item
        {
            Id = 0,
            Name = request.Name.Trim(),
            Material = request.Material.Trim(),
            Category = category
        };

        var created = await itemRepository.AddAsync(entity, cancellationToken);
        return MapToDto(created);
    }

    /// <inheritdoc />
    public async Task<ItemDto?> UpdateAsync(int id, ItemCreateUpdateRequest request, CancellationToken cancellationToken = default)
    {
        var category = await categoryRepository.GetByIdAsync(request.CategoryId, cancellationToken);
        if (category is null)
        {
            return null;
        }

        var entity = new Item
        {
            Id = id,
            Name = request.Name.Trim(),
            Material = request.Material.Trim(),
            Category = category
        };

        var updated = await itemRepository.UpdateAsync(entity, cancellationToken);
        return updated ? MapToDto(entity) : null;
    }

    /// <inheritdoc />
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default) =>
        itemRepository.DeleteAsync(id, cancellationToken);

    private static ItemDto MapToDto(Item item) =>
        new(item.Id, item.Name, item.Material, item.Category.Id, item.Category.Name);
}