using System.ComponentModel.DataAnnotations;

namespace DryCleaning.Contracts.Dtos.Customers;

/// <summary>Запрос на создание или обновление клиента</summary>
public sealed record CustomerCreateUpdateRequest
{
    /// <summary>ФИО клиента</summary>
    [Required]
    [StringLength(200, MinimumLength = 2)]
    public required string FullName { get; init; }

    /// <summary>Номер телефона клиента</summary>
    [Required]
    [Phone]
    [StringLength(30)]
    public required string PhoneNumber { get; init; }
}