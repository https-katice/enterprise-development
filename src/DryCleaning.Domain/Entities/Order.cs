using DryCleaning.Domain.Enums;

namespace DryCleaning.Domain.Entities;

/// <summary>Заказ на чистку изделия</summary>
public sealed class Order
{
    /// <summary>Идентификатор заказа</summary>
    public required int Id { get; init; }

    /// <summary>Клиент, сдавший изделие</summary>
    public required Customer Customer { get; init; }

    /// <summary>Принятое изделие</summary>
    public required Item Item { get; init; }

    /// <summary>Дата приёма изделия</summary>
    public required DateOnly ReceivedOn { get; init; }

    /// <summary>Срок выполнения заказа в днях</summary>
    public required int ProcessingDays { get; init; }

    /// <summary>Статус заказа</summary>
    public required OrderStatus Status { get; init; }
}
