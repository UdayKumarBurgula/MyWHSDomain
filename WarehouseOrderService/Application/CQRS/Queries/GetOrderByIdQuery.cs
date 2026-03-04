namespace Warehouse.OrderService.Application.CQRS.Queries;

/// <summary>
/// get order by id query, it contains the order id, it is used to retrieve an order by its unique identifier and return the order details, including the customer id, the created at date and the list of order lines, each order line contains the line number, the sku and the quantity
/// The handler for this query will return an anonymous object containing the order details, or null if no order is found for the specified id.
/// # Pattern #5: CQRS pattern (Application/CQRS)
/// </summary>
/// <param name="OrderId"></param>
public sealed record GetOrderByIdQuery(Guid OrderId);