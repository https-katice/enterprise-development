using System.ComponentModel.DataAnnotations;
using DryCleaning.Domain.Enums;

namespace DryCleaning.Contracts.Dtos.Orders;

/// <summary>Запрос на создание или обновление заказа</summary>
public sealed record OrderCreateUpdateRequest
{
    /// <summary>Идентификатор клиента</summary>
    [Range(1, int.MaxValue)]
    public required int CustomerId { get; init; }

    /// <summary>Идентификатор изделия</summary>
    [Range(1, int.MaxValue)]
    public required int ItemId { get; init; }

    /// <summary>Дата приёма заказа</summary>
    public required DateOnly ReceivedOn { get; init; }

    /// <summary>Срок выполнения в днях</summary>
    [Range(1, 365)]
    public required int ProcessingDays { get; init; }

    /// <summary>Статус заказа</summary>
    public OrderStatus Status { get; init; } = OrderStatus.Received;
}