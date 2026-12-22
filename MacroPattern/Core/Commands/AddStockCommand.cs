namespace MacroPattern.Core.Commands;

public sealed record AddStockCommand(string ProductName, int Quantity) : ICommand
{
    public string Description => $"Adjust {ProductName} stock by {Quantity}";
    public void Execute(Shop shop) => shop.GetProduct(ProductName).AddStock(Quantity);
}
