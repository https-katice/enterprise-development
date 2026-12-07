namespace DryCleaning.Domain.Entities;

/// <summary>Категория изделия из справочника химчистки</summary>
public sealed class ItemCategory
{
    /// <summary>Идентификатор категории</summary>
    public required int Id { get; init; }

    /// <summary>Название категории</summary>
    public required string Name { get; init; }

    /// <summary>Рекомендуемый вид чистки</summary>
    public required string RecommendedCleaningMethod { get; init; }

    /// <summary>Стоимость чистки одного изделия</summary>
    public required decimal CleaningPrice { get; init; }
}
