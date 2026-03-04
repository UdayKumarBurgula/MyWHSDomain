using Warehouse.OrderService.Domain.Orders;
using Warehouse.OrderService.Domain.ValueObjects;

namespace Warehouse.OrderService.Application.Abstractions;


/// <summary>
/// IOrderRepository: An interface that defines the contract for a repository responsible for managing Order entities.
/// 
/// Pattern 4# Repository pattern (Infrastructure)
/// </summary>
public interface IOrderRepository
{
    Task AddAsync(Order order, CancellationToken ct);
    Task<Order?> GetByIdAsync(OrderId id, CancellationToken ct);
}