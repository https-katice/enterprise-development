using DryCleaning.Contracts.Dtos.Orders;

namespace DryCleaning.Application.Interfaces;

/// <summary>Сервис управления заказами</summary>
public interface IOrderService
{
    /// <summary>Получить все заказы</summary>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Список всех заказов</returns>
    public Task<IReadOnlyList<OrderDto>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Получить заказ по идентификатору</summary>
    /// <param name="id">Идентификатор заказа</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Данные заказа или null</returns>
    public Task<OrderDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Создать новый заказ</summary>
    /// <param name="request">Данные для создания заказа</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Созданный заказ или null, если клиент или изделие не найдены</returns>
    public Task<OrderDto?> CreateAsync(OrderCreateUpdateRequest request, CancellationToken cancellationToken = default);

    /// <summary>Обновить существующий заказ</summary>
    /// <param name="id">Идентификатор заказа</param>
    /// <param name="request">Новые данные заказа</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Обновлённый заказ или null</returns>
    public Task<OrderDto?> UpdateAsync(int id, OrderCreateUpdateRequest request, CancellationToken cancellationToken = default);

    /// <summary>Удалить заказ</summary>
    /// <param name="id">Идентификатор заказа</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>True, если заказ удалён</returns>
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}