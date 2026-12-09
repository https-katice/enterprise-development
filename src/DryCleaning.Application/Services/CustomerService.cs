using DryCleaning.Application.Interfaces;
using DryCleaning.Contracts.Dtos.Customers;
using DryCleaning.Domain.Entities;
using DryCleaning.Domain.Interfaces;

namespace DryCleaning.Application.Services;

/// <summary>Реализация сервиса управления клиентами</summary>
/// <param name="repository">Репозиторий клиентов</param>
public sealed class CustomerService(ICustomerRepository repository) : ICustomerService
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<CustomerDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var customers = await repository.GetAllAsync(cancellationToken);
        return customers.Select(MapToDto).ToList();
    }

    /// <inheritdoc />
    public async Task<CustomerDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var customer = await repository.GetByIdAsync(id, cancellationToken);
        return customer is null ? null : MapToDto(customer);
    }

    /// <inheritdoc />
    public async Task<CustomerDto> CreateAsync(CustomerCreateUpdateRequest request, CancellationToken cancellationToken = default)
    {
        var entity = new Customer
        {
            Id = 0,
            FullName = request.FullName.Trim(),
            PhoneNumber = request.PhoneNumber.Trim()
        };

        var created = await repository.AddAsync(entity, cancellationToken);
        return MapToDto(created);
    }

    /// <inheritdoc />
    public async Task<CustomerDto?> UpdateAsync(int id, CustomerCreateUpdateRequest request, CancellationToken cancellationToken = default)
    {
        var entity = new Customer
        {
            Id = id,
            FullName = request.FullName.Trim(),
            PhoneNumber = request.PhoneNumber.Trim()
        };

        var updated = await repository.UpdateAsync(entity, cancellationToken);
        return updated ? MapToDto(entity) : null;
    }

    /// <inheritdoc />
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default) =>
        repository.DeleteAsync(id, cancellationToken);

    private static CustomerDto MapToDto(Customer customer) =>
        new(customer.Id, customer.FullName, customer.PhoneNumber);
}