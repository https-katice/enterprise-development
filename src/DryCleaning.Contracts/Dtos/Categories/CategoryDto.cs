namespace DryCleaning.Contracts.Dtos.Categories;

/// <summary>Данные категории изделия</summary>
public sealed record CategoryDto(
    int Id,
    string Name,
    string RecommendedCleaningMethod,
    decimal CleaningPrice);