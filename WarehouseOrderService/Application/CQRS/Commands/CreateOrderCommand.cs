namespace Warehouse.OrderService.Application.CQRS.Commands;

// # Pattern #5: CQRS pattern (Application/CQRS)

/// <summary>
/// command to create a new order, it contains the customer id and the list of order lines, each order line contains the line number, the sku and the quantity
/// </summary>
/// <param name="CustomerId"></param>
/// <param name="Lines"></param>
public sealed record CreateOrderCommand(Guid CustomerId, List<CreateOrderLineDto> Lines);


/// <summary>
/// create order line dto, it contains the line number, the sku and the quantity
/// </summary>
/// <param name="LineNumber"></param>
/// <param name="Sku"></param>
/// <param name="Quantity"></param>
public sealed record CreateOrderLineDto(int LineNumber, string Sku, int Quantity);