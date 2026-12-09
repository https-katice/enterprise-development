using DryCleaning.Domain.Enums;

namespace DryCleaning.Contracts.Dtos.Orders;

/// <summary>Данные заказа на чистку</summary>
public sealed record OrderDto(
    int Id,
    int CustomerId,
    string CustomerFullName,
    int ItemId,
    string ItemName,
    DateOnly ReceivedOn,
    int ProcessingDays,
    OrderStatus Status);