namespace DryCleaning.Domain.Entities;

/// <summary>Клиент химчистки</summary>
public sealed class Customer
{
    /// <summary>Идентификатор клиента</summary>
    public required int Id { get; init; }

    /// <summary>Фамилия, имя и отчество клиента</summary>
    public required string FullName { get; init; }

    /// <summary>Номер телефона клиента</summary>
    public required string PhoneNumber { get; init; }
}
