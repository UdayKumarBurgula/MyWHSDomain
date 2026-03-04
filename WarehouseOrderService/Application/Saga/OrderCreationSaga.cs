using Warehouse.OrderService.Application.CQRS.Commands;
using Warehouse.OrderService.Application.CQRS.Handlers;

namespace Warehouse.OrderService.Application.Saga;

public sealed class OrderCreationSaga
{
    private readonly CreateOrderHandler _createOrder;

    public OrderCreationSaga(CreateOrderHandler createOrder)
    {
        _createOrder = createOrder;
    }

    public async Task<Guid> StartAsync(CreateOrderCommand cmd, CancellationToken ct)
    {
        // Step 1: Create Order
        var orderId = await _createOrder.Handle(cmd, ct);

        // Step 2: Reserve Inventory (stub for learning)
        var reserved = await ReserveInventoryStubAsync(cmd, ct);

        if (!reserved)
        {
            // Compensation step would happen here:
            // e.g., CancelOrder command, release holds, etc.
            // For now we just throw.
            throw new Exception($"Inventory reservation failed for order {orderId}");
        }

        return orderId;
    }

    private static Task<bool> ReserveInventoryStubAsync(CreateOrderCommand cmd, CancellationToken ct)
    {
        // TODO: replace with HTTP call or event-driven reserve (Inventory service)
        return Task.FromResult(true);
    }
}