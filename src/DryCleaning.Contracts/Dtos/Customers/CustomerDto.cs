namespace DryCleaning.Contracts.Dtos.Customers;

/// <summary>Данные клиента химчистки</summary>
public sealed record CustomerDto(
    int Id,
    string FullName,
    string PhoneNumber);