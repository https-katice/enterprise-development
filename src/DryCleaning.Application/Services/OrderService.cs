using DryCleaning.Application.Interfaces;
using DryCleaning.Contracts.Dtos.Orders;
using DryCleaning.Domain.Entities;
using DryCleaning.Domain.Interfaces;

namespace DryCleaning.Application.Services;

/// <summary>Реализация сервиса управления заказами</summary>
/// <param name="orderRepository">Репозиторий заказов</param>
/// <param name="customerRepository">Репозиторий клиентов</param>
/// <param name="itemRepository">Репозиторий изделий</param>
public sealed class OrderService(
    IOrderRepository orderRepository,
    ICustomerRepository customerRepository,
    IItemRepository itemRepository) : IOrderService
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<OrderDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var orders = await orderRepository.GetAllAsync(cancellationToken);
        return orders.Select(MapToDto).ToList();
    }

    /// <inheritdoc />
    public async Task<OrderDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var order = await orderRepository.GetByIdAsync(id, cancellationToken);
        return order is null ? null : MapToDto(order);
    }

    /// <inheritdoc />
    public async Task<OrderDto?> CreateAsync(OrderCreateUpdateRequest request, CancellationToken cancellationToken = default)
    {
        var customer = await customerRepository.GetByIdAsync(request.CustomerId, cancellationToken);
        var item = await itemRepository.GetByIdAsync(request.ItemId, cancellationToken);
        if (customer is null || item is null)
        {
            return null;
        }

        var entity = new Order
        {
            Id = 0,
            Customer = customer,
            Item = item,
            ReceivedOn = request.ReceivedOn,
            ProcessingDays = request.ProcessingDays,
            Status = request.Status
        };

        var created = await orderRepository.AddAsync(entity, cancellationToken);
        return MapToDto(created);
    }

    /// <inheritdoc />
    public async Task<OrderDto?> UpdateAsync(int id, OrderCreateUpdateRequest request, CancellationToken cancellationToken = default)
    {
        var customer = await customerRepository.GetByIdAsync(request.CustomerId, cancellationToken);
        var item = await itemRepository.GetByIdAsync(request.ItemId, cancellationToken);
        if (customer is null || item is null)
        {
            return null;
        }

        var entity = new Order
        {
            Id = id,
            Customer = customer,
            Item = item,
            ReceivedOn = request.ReceivedOn,
            ProcessingDays = request.ProcessingDays,
            Status = request.Status
        };

        var updated = await orderRepository.UpdateAsync(entity, cancellationToken);
        return updated ? MapToDto(entity) : null;
    }

    /// <inheritdoc />
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default) =>
        orderRepository.DeleteAsync(id, cancellationToken);

    private static OrderDto MapToDto(Order order) =>
        new(
            order.Id,
            order.Customer.Id,
            order.Customer.FullName,
            order.Item.Id,
            order.Item.Name,
            order.ReceivedOn,
            order.ProcessingDays,
            order.Status);
}