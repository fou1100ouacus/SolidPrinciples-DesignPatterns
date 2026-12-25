namespace DecoratorPattern.Core;

public sealed record OrderLine(int ProductId, int Quantity, decimal UnitPrice)
{
    public decimal Total => Quantity * UnitPrice;
}
