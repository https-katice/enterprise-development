namespace DryCleaning.Contracts.Dtos.Analytics;

/// <summary>Количество заказов клиента</summary>
public sealed record CustomerItemCountDto(
    int CustomerId,
    string CustomerName,
    int ItemCount);