using DryCleaning.Contracts.Dtos.Customers;

namespace DryCleaning.Application.Interfaces;

/// <summary>Сервис управления клиентами</summary>
public interface ICustomerService
{
    /// <summary>Получить всех клиентов</summary>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Список всех клиентов</returns>
    public Task<IReadOnlyList<CustomerDto>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Получить клиента по идентификатору</summary>
    /// <param name="id">Идентификатор клиента</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Данные клиента или null</returns>
    public Task<CustomerDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Создать нового клиента</summary>
    /// <param name="request">Данные для создания клиента</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Созданный клиент</returns>
    public Task<CustomerDto> CreateAsync(CustomerCreateUpdateRequest request, CancellationToken cancellationToken = default);

    /// <summary>Обновить данные клиента</summary>
    /// <param name="id">Идентификатор клиента</param>
    /// <param name="request">Новые данные клиента</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>Обновлённый клиент или null</returns>
    public Task<CustomerDto?> UpdateAsync(int id, CustomerCreateUpdateRequest request, CancellationToken cancellationToken = default);

    /// <summary>Удалить клиента</summary>
    /// <param name="id">Идентификатор клиента</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    /// <returns>True, если клиент удалён</returns>
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}