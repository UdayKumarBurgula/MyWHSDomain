using Warehouse.OrderService.Domain.Common;

namespace Warehouse.OrderService.Domain.ValueObjects;


// Pattern#1 ValueObject pattern (Domain/Common)

/// <summary>
/// Quantity: The number of units of a product in an order, used to specify the amount of a product being ordered and to manage inventory levels.
/// </summary>
/// <param name="Value"></param>
public readonly record struct Quantity(int Value)
{
    public static Quantity Create(int value)
    {
        if (value <= 0) throw new DomainException("Quantity must be > 0.");
        return new Quantity(value);
    }
}