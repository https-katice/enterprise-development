namespace DryCleaning.Contracts.Dtos.Analytics;

/// <summary>Статистика популярности категории изделий</summary>
public sealed record CategoryPopularityDto(
    int CategoryId,
    string CategoryName,
    int OrderCount);
