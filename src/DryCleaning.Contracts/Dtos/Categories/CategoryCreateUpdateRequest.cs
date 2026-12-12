using System.ComponentModel.DataAnnotations;

namespace DryCleaning.Contracts.Dtos.Categories;

/// <summary>Запрос на создание или обновление категории изделий</summary>
public sealed class CategoryCreateUpdateRequest
{
    /// <summary>Название категории</summary>
    [Required(ErrorMessage = "Название категории обязательно.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Название категории должно содержать от 2 до 100 символов.")]
    public required string Name { get; init; }

    /// <summary>Рекомендуемый вид чистки</summary>
    [Required(ErrorMessage = "Рекомендуемый вид чистки обязателен.")]
    [StringLength(300, MinimumLength = 3, ErrorMessage = "Описание вида чистки должно содержать от 3 до 300 символов.")]
    public required string RecommendedCleaningMethod { get; init; }

    /// <summary>Стоимость чистки изделия данной категории</summary>
    [Range(typeof(decimal), "0.01", "1000000", ParseLimitsInInvariantCulture = true, ErrorMessage = "Стоимость чистки должна быть больше 0.")]
    public required decimal CleaningPrice { get; init; }
}