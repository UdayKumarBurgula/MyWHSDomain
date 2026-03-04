namespace Warehouse.OrderService.Domain.Common;


/// <summary>
/// Pattern#1 ValueObject pattern (Domain/Common)
/// </summary>
public sealed class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}