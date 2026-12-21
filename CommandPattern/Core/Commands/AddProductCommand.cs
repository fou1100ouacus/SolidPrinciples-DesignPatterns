namespace CommandPattern.Core.Commands;

internal class AddProductCommand : ICommand
{
    private readonly Order _order;
    private readonly Product _product;
    private readonly double _quantity;

    public AddProductCommand(Order order, Product product, double quantity)
    {
        _order = order;
        _product = product;
        _quantity = quantity;
    }

    public void Execute() => _order.AddProduct(_product, _quantity);
}
