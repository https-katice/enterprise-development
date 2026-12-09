using DryCleaning.Domain.Entities;

namespace DryCleaning.Domain.Interfaces;

/// <summary>Репозиторий для работы с заказами</summary>
public interface IOrderRepository
{
    /// <summary>Получить все заказы</summary>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Список всех заказов</returns>
    public Task<IReadOnlyList<Order>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Получить заказ по идентификатору</summary>
    /// <param name="id">Идентификатор заказа</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Найденный заказ или null</returns>
    public Task<Order?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Добавить новый заказ</summary>
    /// <param name="order">Добавляемый заказ</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Созданный заказ с присвоенным идентификатором</returns>
    public Task<Order> AddAsync(Order order, CancellationToken cancellationToken = default);

    /// <summary>Обновить существующий заказ</summary>
    /// <param name="order">Обновляемые данные заказа</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>True, если заказ найден и обновлён</returns>
    public Task<bool> UpdateAsync(Order order, CancellationToken cancellationToken = default);

    /// <summary>Удалить заказ по идентификатору</summary>
    /// <param name="id">Идентификатор заказа</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>True, если заказ найден и удалён</returns>
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}