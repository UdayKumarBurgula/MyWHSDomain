namespace Warehouse.OrderService.Domain.ValueObjects;

// Pattern#1 ValueObject pattern (Domain/Common)

/// <summary>
/// OrderId: A unique identifier for an order, used to track and manage orders within the system.
/// </summary>
/// <param name="Value"></param>
public readonly record struct OrderId(Guid Value)
{
    public static OrderId New() => new(Guid.NewGuid());
}


/// <summary>
/// CustomerId: A unique identifier for a customer, used to associate orders with specific customers and manage customer-related data.
/// </summary>
/// <param name="Value"></param>
public readonly record struct CustomerId(Guid Value)
{
    public static CustomerId Create(Guid value)
    {
        if (value == Guid.Empty) throw new Domain.Common.DomainException("CustomerId is required.");
        return new CustomerId(value);
    }
}