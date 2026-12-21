namespace CommandPattern.Core;

internal class Order
{
    public int Id { get; } = Random.Shared.Next(1, 1000);
    private readonly List<OrderLine> _lines = new();
    public IEnumerable<OrderLine> Lines => _lines.AsReadOnly();

    public void AddProduct(Product product, double quantity)
    {
        if (!double.IsFinite(quantity) || quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity));

        _lines.Add(new OrderLine { ProductId = product.Id, UnitPrice = product.UnitPrice, Quantity = quantity });
        Console.WriteLine($"Product '{product.Name}' added. Order now contains {_lines.Count} line(s).");
    }
}
