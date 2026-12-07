namespace DryCleaning.Domain.Enums;

/// <summary>Статус заказа химчистки</summary>
public enum OrderStatus
{
    /// <summary>Изделие принято</summary>
    Received = 0,

    /// <summary>Изделие в обработке</summary>
    InProgress = 1,

    /// <summary>Заказ выполнен</summary>
    Completed = 2
}
