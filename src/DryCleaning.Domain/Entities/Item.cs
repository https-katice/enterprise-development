namespace DryCleaning.Domain.Entities;

/// <summary>Изделие, принятое в химчистку</summary>
public sealed class Item
{
    /// <summary>Идентификатор изделия</summary>
    public required int Id { get; init; }

    /// <summary>Наименование изделия</summary>
    public required string Name { get; init; }

    /// <summary>Категория изделия</summary>
    public required ItemCategory Category { get; init; }

    /// <summary>Материал изделия</summary>
    public required string Material { get; init; }
}
