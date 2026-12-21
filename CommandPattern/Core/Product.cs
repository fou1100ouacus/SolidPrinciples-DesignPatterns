namespace CommandPattern.Core;

internal class Product
{
    public Product(int id, string name, double unitPrice, double stockBalance)
    {
        Id = id;
        Name = name;
        UnitPrice = unitPrice;
        StockBalance = stockBalance;
    }

    public int Id { get; }
    public string Name { get; }
    public double UnitPrice { get; }
    public double StockBalance { get; private set; }

    public void AddStock(double quantity)
    {
        var balance = StockBalance + quantity;
        if (!double.IsFinite(balance) || balance < 0)
            throw new InvalidOperationException($"Insufficient stock for {Name}.");

        StockBalance = balance;
        Console.WriteLine($"Product '{Name}' stock changed to {StockBalance}.");
    }
}
