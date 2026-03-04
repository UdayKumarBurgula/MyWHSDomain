using Warehouse.OrderService.Application.Abstractions;
using Warehouse.OrderService.Application.CQRS.Queries;
using Warehouse.OrderService.Domain.ValueObjects;

namespace Warehouse.OrderService.Application.CQRS.Handlers;

/// <summary>
/// Handles queries to retrieve an order by its unique identifier.
/// </summary>
/// <remarks>This handler is typically used in query processing scenarios to fetch order details for a given order
/// ID. The returned object includes basic order information and a collection of order lines. If no order is found for
/// the specified ID, the handler returns null.</remarks>
/// 
/// # Pattern #5: CQRS pattern (Application/CQRS)
public sealed class GetOrderByIdHandler
{
    private readonly IOrderRepository _repo;

    public GetOrderByIdHandler(IOrderRepository repo) => _repo = repo;

    public async Task<object?> Handle(GetOrderByIdQuery q, CancellationToken ct)
    {
        var order = await _repo.GetByIdAsync(new OrderId(q.OrderId), ct);
        if (order is null) return null;

        return new
        {
            orderId = order.Id.Value,
            customerId = order.CustomerId.Value,
            createdAtUtc = order.CreatedAtUtc,
            lines = order.Lines.Select(l => new { l.LineNumber, sku = l.Sku.Value, quantity = l.Quantity.Value })
        };
    }
}