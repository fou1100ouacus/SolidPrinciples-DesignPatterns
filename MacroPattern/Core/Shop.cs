namespace MacroPattern.Core;

public sealed class Product(string name, decimal price, int stock)
{
    public string Name { get; } = name;
    public decimal Price { get; } = price;
    public int Stock { get; private set; } = stock;

    public void AddStock(int quantity)
    {
        var next = checked(Stock + quantity);
        if (next < 0) throw new InvalidOperationException($"Insufficient stock for {Name}.");
        Stock = next;
    }

    internal Product Copy() => new(Name, Price, Stock);
}

public sealed record OrderLine(string ProductName, decimal UnitPrice, int Quantity)
{
    public decimal Total => UnitPrice * Quantity;
}

public sealed class Order
{
    private readonly List<OrderLine> lines = [];
    public IReadOnlyList<OrderLine> Lines => lines.AsReadOnly();
    public decimal Total => lines.Sum(line => line.Total);
    public int Quantity => lines.Sum(line => line.Quantity);

    public void AddProduct(Product product, int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        var index = lines.FindIndex(line => line.ProductName == product.Name && line.UnitPrice == product.Price);
        if (index < 0) lines.Add(new(product.Name, product.Price, quantity));
        else lines[index] = lines[index] with { Quantity = checked(lines[index].Quantity + quantity) };
    }

    internal void CopyFrom(Order other)
    {
        lines.Clear();
        lines.AddRange(other.lines);
    }
}

public sealed class Shop
{
    private readonly Dictionary<string, Product> products;
    public Order Order { get; private set; } = new();
    public IReadOnlyDictionary<string, Product> Products => products;

    public Shop() : this(new Dictionary<string, Product>(StringComparer.OrdinalIgnoreCase)
    {
        ["Laptop"] = new("Laptop", 1200m, 10),
        ["Keyboard"] = new("Keyboard", 75m, 30),
        ["Mouse"] = new("Mouse", 35m, 40)
    }) { }

    private Shop(Dictionary<string, Product> products) => this.products = products;

    public Product GetProduct(string name) => products.TryGetValue(name, out var product)
        ? product : throw new InvalidOperationException($"Unknown product: {name}.");

    public void StartOrder() => Order = new Order();

    internal Shop Copy()
    {
        var copy = new Shop(products.ToDictionary(p => p.Key, p => p.Value.Copy(), StringComparer.OrdinalIgnoreCase));
        copy.Order.CopyFrom(Order);
        return copy;
    }

    internal void Apply(Shop copy)
    {
        foreach (var (name, product) in products)
            product.AddStock(copy.products[name].Stock - product.Stock);
        Order.CopyFrom(copy.Order);
    }
}
