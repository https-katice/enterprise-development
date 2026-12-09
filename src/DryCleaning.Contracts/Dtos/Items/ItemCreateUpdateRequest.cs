using System.ComponentModel.DataAnnotations;

namespace DryCleaning.Contracts.Dtos.Items;

/// <summary>Запрос на создание или обновление изделия</summary>
public sealed record ItemCreateUpdateRequest
{
    /// <summary>Наименование изделия</summary>
    [Required]
    [StringLength(150, MinimumLength = 2)]
    public required string Name { get; init; }

    /// <summary>Идентификатор категории</summary>
    [Range(1, int.MaxValue)]
    public required int CategoryId { get; init; }

    /// <summary>Материал изделия</summary>
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public required string Material { get; init; }
}