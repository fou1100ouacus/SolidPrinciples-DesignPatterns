using OnlineOrders.Core;

var products = new ProductDataReader().GetProducts().ToList();
var order = new Order();

Console.WriteLine("Product list:");
foreach (var product in products)
    Console.WriteLine($"{product.Id}. {product.Name} ({product.UnitPrice:N2})");

while (true)
{
    Console.Write("Enter product ID (0 to finish adding): ");
    var input = Console.ReadLine();
    if (input is null) return;
    if (input == "0") break;
    if (!int.TryParse(input, out var id) || products.FirstOrDefault(p => p.Id == id) is not Product product)
    {
        Console.WriteLine("Choose a valid product ID.");
        continue;
    }

    Console.Write("Enter quantity: ");
    var quantityInput = Console.ReadLine();
    if (quantityInput is null) return;
    if (!double.TryParse(quantityInput, out var quantity) || !double.IsFinite(quantity) || quantity <= 0)
    {
        Console.WriteLine("Quantity must be a positive number.");
        continue;
    }

    order.Lines.Add(new OrderLine { ProductId = product.Id, Quantity = quantity, UnitPrice = product.UnitPrice });
}

if (order.Lines.Count == 0)
{
    Console.WriteLine("No products added.");
    return;
}

while (true)
{
    Console.WriteLine($"\nOrder state: {order.State.Name}");
    Console.WriteLine("1. Confirm\n2. Process\n3. Cancel\n4. Ship\n5. Deliver\n6. Return\n0. Exit");
    Console.Write("Select action: ");
    var input = Console.ReadLine();
    if (input is null || input == "0") break;

    try
    {
        switch (input)
        {
            case "1": order.Confirm(); break;
            case "2": order.Process(); break;
            case "3": order.Cancel(); break;
            case "4": order.Ship(); break;
            case "5": order.Deliver(); break;
            case "6": order.Return(); break;
            default: Console.WriteLine("Choose an action from 0 to 6."); continue;
        }

        Console.WriteLine($"Order state changed to: {order.State.Name}");
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine(ex.Message);
    }
}
