namespace DryCleaning.Contracts.Dtos.Analytics;

/// <summary>Информация о расходах клиента на услуги химчистки</summary>
public sealed record CustomerSpendingDto(
    int CustomerId,
    string CustomerName,
    decimal TotalSpent);