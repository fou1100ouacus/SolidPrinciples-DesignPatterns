using CommandPattern.Core;
using CommandPattern.Core.Commands;

var products = new[]
{
    new Product(1, "Laptop", 20000, 10),
    new Product(2, "Keyboard", 300, 50),
    new Product(3, "Mouse", 150, 70)
};

while (true)
{
    var order = new Order();
    var invoker = new CommandInvoker();
    var pending = new Dictionary<int, int>();

    while (true)
    {
        Console.WriteLine("Select one of the below commands:");
        foreach (var product in products)
            Console.WriteLine($"{product.Id}. Add {product.Name} (stock: {product.StockBalance})");
        Console.WriteLine("0. Process order");
        var input = Console.ReadLine();
        if (input is null) return;
        if (input == "0") break;

        if (!int.TryParse(input, out var id) || products.FirstOrDefault(p => p.Id == id) is not Product selectedProduct)
        {
            Console.WriteLine("Choose a valid command.");
            continue;
        }

        var reserved = pending.GetValueOrDefault(id);
        if (reserved + 1 > selectedProduct.StockBalance)
        {
            Console.WriteLine($"No more {selectedProduct.Name} units available for this order.");
            continue;
        }

        // Queue both actions. The receivers change only when commands execute.
        invoker.AddCommand(new AddProductCommand(order, selectedProduct, 1));
        invoker.AddCommand(new AddStockCommand(selectedProduct, -1));
        pending[id] = reserved + 1;
        Console.WriteLine($"Queued {selectedProduct.Name}.");
    }

    if (pending.Count == 0)
    {
        Console.WriteLine("No products queued. Exiting.");
        break;
    }

    invoker.ExecuteCommands();
    var totalQuantity = order.Lines.Sum(line => line.Quantity);
    var totalPrice = order.Lines.Sum(line => line.Quantity * line.UnitPrice);
    Console.WriteLine($"Order #{order.Id} created. Quantity = {totalQuantity}, Total price = {totalPrice:N2}");
    Console.Write("Create another order? (y/n): ");
    if (!string.Equals(Console.ReadLine(), "y", StringComparison.OrdinalIgnoreCase)) break;
    Console.WriteLine();
}
