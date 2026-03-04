using Warehouse.OrderService.Application.Abstractions;
using Warehouse.OrderService.Application.CQRS.Commands;
using Warehouse.OrderService.Domain.Orders;
using Warehouse.OrderService.Domain.ValueObjects;

namespace Warehouse.OrderService.Application.CQRS.Handlers;

/// <summary>
/// Handles the creation of new orders by processing a create order command and persisting the resulting order.
/// </summary>
/// <remarks>This handler coordinates the creation of an order and its associated lines, and saves the order using
/// the provided repository. It is typically used in command handling scenarios within an application that follows the
/// CQRS pattern.</remarks>
/// 
/// # Pattern #5: CQRS pattern (Application/CQRS)
public sealed class CreateOrderHandler
{
    private readonly IOrderRepository _repo;

    public CreateOrderHandler(IOrderRepository repo) => _repo = repo;

    public async Task<Guid> Handle(CreateOrderCommand cmd, CancellationToken ct)
    {
        var customerId = CustomerId.Create(cmd.CustomerId);

        var lines = cmd.Lines.Select(l => OrderLine.Create(l.LineNumber, l.Sku, l.Quantity));
        var order = Order.Create(customerId, lines);

        await _repo.AddAsync(order, ct);
        return order.Id.Value;
    }
}