using System.ComponentModel.DataAnnotations;

namespace DryCleaning.Contracts.Dtos.Categories;

/// <summary>Запрос на создание или обновление категории изделий</summary>
public sealed record CategoryCreateUpdateRequest
{
    /// <summary>Название категории</summary>
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public required string Name { get; init; }

    /// <summary>Рекомендуемый вид чистки</summary>
    [Required]
    [StringLength(300, MinimumLength = 2)]
    public required string RecommendedCleaningMethod { get; init; }

    /// <summary>Стоимость чистки</summary>
    [Range(typeof(decimal), "0.01", "1000000")]
    public required decimal CleaningPrice { get; init; }
}