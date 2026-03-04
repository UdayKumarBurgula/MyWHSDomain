using System.Collections.Concurrent;
using Warehouse.OrderService.Application.Abstractions;
using Warehouse.OrderService.Domain.Orders;
using Warehouse.OrderService.Domain.ValueObjects;

namespace Warehouse.OrderService.Infrastructure.Repositories;


/// <summary>
/// InMemoryOrderRepository: An in-memory implementation of the IOrderRepository interface, 
/// used for testing or simple scenarios where persistence is not required. 
/// It uses a thread-safe ConcurrentDictionary to store orders, 
/// allowing for concurrent access and modifications without the need for external synchronization.
/// 
/// Pattern 4# Repository pattern (Infrastructure)
/// </summary>
public sealed class InMemoryOrderRepository : IOrderRepository
{
    private readonly ConcurrentDictionary<Guid, Order> _store = new();

    public Task AddAsync(Order order, CancellationToken ct)
    {
        _store[order.Id.Value] = order;
        return Task.CompletedTask;
    }

    public Task<Order?> GetByIdAsync(OrderId id, CancellationToken ct)
    {
        _store.TryGetValue(id.Value, out var order);
        return Task.FromResult(order);
    }
}