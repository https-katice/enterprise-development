namespace DryCleaning.Domain.Enums;

/// <summary>Статус заказа химчистки</summary>
public enum OrderStatus
{
    /// <summary>Изделие принято</summary>
    Received,

    /// <summary>Изделие в обработке</summary>
    InProgress,

    /// <summary>Заказ выполнен</summary>
    Completed
}
