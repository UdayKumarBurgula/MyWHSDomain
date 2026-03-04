using Warehouse.OrderService.Domain.ValueObjects;

namespace Warehouse.OrderService.Domain.Orders;


/// <summary>
/// OrderLine: Represents a single line item in an order, containing details about the product being ordered, 
/// such as the SKU and quantity. 
/// Each order can have multiple order lines, allowing for the inclusion of multiple products in a single order.
/// Pattern#2: Aggregate pattern (Order aggregate root + validation)
/// </summary>
public sealed class OrderLine
{
    public int LineNumber { get; }
    public Sku Sku { get; }
    public Quantity Quantity { get; }

    private OrderLine(int lineNumber, Sku sku, Quantity quantity)
    {
        LineNumber = lineNumber;
        Sku = sku;
        Quantity = quantity;
    }

    public static OrderLine Create(int lineNumber, string sku, int quantity)
    {
        if (lineNumber <= 0) throw new Common.DomainException("LineNumber must be > 0.");
        return new OrderLine(lineNumber, Sku.Create(sku), Quantity.Create(quantity));
    }
}