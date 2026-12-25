namespace DecoratorPattern.Core;

public sealed class Order
{
    private readonly List<OrderLine> lines = [];
    public IReadOnlyList<OrderLine> Lines => lines.AsReadOnly();
    public decimal Total => lines.Sum(line => line.Total);

    public void AddLine(int productId, int quantity, decimal unitPrice)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(productId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        ArgumentOutOfRangeException.ThrowIfNegative(unitPrice);
        lines.Add(new(productId, quantity, unitPrice));
    }

    internal Order Snapshot()
    {
        var copy = new Order();
        copy.lines.AddRange(lines);
        return copy;
    }
}
