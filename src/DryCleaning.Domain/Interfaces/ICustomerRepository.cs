using DryCleaning.Domain.Entities;

namespace DryCleaning.Domain.Interfaces;

/// <summary>Репозиторий для работы с клиентами</summary>
public interface ICustomerRepository
{
    /// <summary>Получить всех клиентов</summary>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Список всех клиентов</returns>
    public Task<IReadOnlyList<Customer>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Получить клиента по идентификатору</summary>
    /// <param name="id">Идентификатор клиента</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Найденный клиент или null</returns>
    public Task<Customer?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Добавить нового клиента</summary>
    /// <param name="customer">Добавляемый клиент</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Созданный клиент с присвоенным идентификатором</returns>
    public Task<Customer> AddAsync(Customer customer, CancellationToken cancellationToken = default);

    /// <summary>Обновить данные клиента</summary>
    /// <param name="customer">Обновляемые данные клиента</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>True, если клиент найден и обновлён</returns>
    public Task<bool> UpdateAsync(Customer customer, CancellationToken cancellationToken = default);

    /// <summary>Удалить клиента по идентификатору</summary>
    /// <param name="id">Идентификатор клиента</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>True, если клиент найден и удалён</returns>
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}