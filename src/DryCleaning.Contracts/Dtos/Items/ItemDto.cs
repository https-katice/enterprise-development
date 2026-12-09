namespace DryCleaning.Contracts.Dtos.Items;

/// <summary>Данные принятого изделия</summary>
public sealed record ItemDto(
    int Id,
    string Name,
    string Material,
    int CategoryId,
    string CategoryName);