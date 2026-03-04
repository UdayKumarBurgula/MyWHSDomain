using Warehouse.OrderService.Domain.Common;

namespace Warehouse.OrderService.Domain.ValueObjects;


/// <summary>
/// sku: Stock Keeping Unit.
/// A unique identifier for a product variant, used for inventory management and sales tracking.
/// example: 
/// ProductId: 9d2f4c...
/// SKU: LAPTOP-DELL-16GB
/// Barcode: 8901234567890
/// Pattern#1 ValueObject pattern (Domain/Common)
/// </summary>
/// <param name="Value"></param>
public sealed record Sku(string Value) : ValueObject
{
    public static Sku Create(string? value)
    {
        var v = (value ?? "").Trim();
        if (v.Length is < 2 or > 50)
            throw new DomainException("SKU must be 2 to 50 characters.");
        return new Sku(v.ToUpperInvariant());
    }
}