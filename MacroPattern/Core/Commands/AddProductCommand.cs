namespace MacroPattern.Core.Commands;

public sealed record AddProductCommand(string ProductName, int Quantity) : ICommand
{
    public string Description => $"Add {Quantity} {ProductName} to order";
    public void Execute(Shop shop) => shop.Order.AddProduct(shop.GetProduct(ProductName), Quantity);
}
