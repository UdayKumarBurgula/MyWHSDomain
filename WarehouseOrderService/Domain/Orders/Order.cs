using Microsoft.Extensions.Options;
using System.ComponentModel.DataAnnotations;
using System.Data;
using Warehouse.OrderService.Domain.Common;
using Warehouse.OrderService.Domain.ValueObjects;

namespace Warehouse.OrderService.Domain.Orders;


/// <summary>
/// Order: Represents a customer's order, containing information about the customer, the order lines, and the order's creation time.
/// Domain/Orders/Order.cs (Aggregate Root)
/// 
/// Validation rules:
/// CustomerId required
/// At least 1 line
/// No duplicate line numbers
/// No duplicate SKU(optional business rule)
/// 
/// Pattern#2: Aggregate pattern (Order aggregate root + validation)
/// </summary>
public sealed class Order
{
    private readonly List<OrderLine> _lines = [];

    public OrderId Id { get; }
    public CustomerId CustomerId { get; }
    public DateTimeOffset CreatedAtUtc { get; }
    public IReadOnlyList<OrderLine> Lines => _lines;

    private Order(OrderId id, CustomerId customerId)
    {
        Id = id;
        CustomerId = customerId;
        CreatedAtUtc = DateTimeOffset.UtcNow;
    }

    public static Order Create(CustomerId customerId, IEnumerable<OrderLine> lines)
    {
        var materialized = (lines ?? []).ToList();
        if (materialized.Count == 0) throw new DomainException("Order must have at least one line.");

        // Cross-line invariants
        if (materialized.GroupBy(l => l.LineNumber).Any(g => g.Count() > 1))
            throw new DomainException("Duplicate line numbers are not allowed.");

        if (materialized.GroupBy(l => l.Sku.Value).Any(g => g.Count() > 1))
            throw new DomainException("Duplicate SKUs are not allowed (merge quantities or allow duplicates by rule).");

        var order = new Order(OrderId.New(), customerId);
        order._lines.AddRange(materialized);
        return order;
    }

    /// <summary>
    /// IterateLines: A method to iterate over the order lines, allowing for processing of each line item in the order.
    /// Pattern #3: Iterator pattern (Domain/Orders/Order.cs)
    /// </summary>
    /// <returns></returns>
    public IEnumerable<OrderLine> IterateLines()
    {
        foreach (var line in _lines)
            yield return line;
    }



}