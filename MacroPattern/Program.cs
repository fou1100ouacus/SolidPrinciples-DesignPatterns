using MacroPattern.Core;
using MacroPattern.Core.Commands;

if (args.Contains("--self-test"))
{
    RunSelfTest();
    return;
}

var shop = new Shop();
var invoker = new CommandInvoker();
var storage = MacroStorage.Instance;

Console.WriteLine("Macro Pattern Demo");
while (true)
{
    Console.WriteLine("""

        1. Queue laptop
        2. Queue keyboard
        3. Queue mouse
        4. Save queued commands as a macro
        5. Replay a macro as a new order
        6. Show queue and stock
        7. Clear queue
        0. Process order
        Q. Quit
        """);
    Console.Write("Choice: ");
    var choice = Console.ReadLine()?.Trim();
    if (choice is null || choice.Equals("q", StringComparison.OrdinalIgnoreCase)) break;

    try
    {
        switch (choice)
        {
            case "1": QueueProduct("Laptop"); break;
            case "2": QueueProduct("Keyboard"); break;
            case "3": QueueProduct("Mouse"); break;
            case "4":
                var macro = storage.CreateMacro(invoker.GetCommands());
                Console.WriteLine($"Saved {macro.Description} with {macro.Commands.Count} commands.");
                break;
            case "5":
                if (invoker.GetCommands().Count != 0)
                    throw new InvalidOperationException("Process or clear the current queue first.");
                foreach (var saved in storage.GetMacros())
                    Console.WriteLine($"  #{saved.Id} | {saved.Commands.Count} commands | {saved.CreatedAt:O}");
                Console.Write("Macro ID: ");
                if (!int.TryParse(Console.ReadLine(), out var id))
                    throw new InvalidOperationException("Enter a numeric macro ID.");
                invoker.AddCommand(storage.GetMacro(id));
                ProcessOrder();
                break;
            case "6":
                foreach (var command in invoker.GetCommands()) Console.WriteLine($"  {command.Description}");
                foreach (var product in shop.Products.Values) Console.WriteLine($"  {product.Name}: {product.Stock} in stock");
                break;
            case "7":
                invoker.Clear();
                Console.WriteLine("Queue cleared.");
                break;
            case "0": ProcessOrder(); break;
            default: Console.WriteLine("Unknown choice."); break;
        }
    }
    catch (Exception ex) when (ex is InvalidOperationException or ArgumentException)
    {
        Console.WriteLine(ex.Message);
    }
}

void QueueProduct(string name)
{
    invoker.AddCommand(new AddProductCommand(name, 1));
    invoker.AddCommand(new AddStockCommand(name, -1));
    Console.WriteLine($"Queued {name} and stock adjustment.");
}

void ProcessOrder()
{
    if (invoker.GetCommands().Count == 0)
        throw new InvalidOperationException("The queue is empty.");
    invoker.ExecuteCommands(shop);
    foreach (var line in shop.Order.Lines)
        Console.WriteLine($"  {line.ProductName} x{line.Quantity} = {line.Total:C}");
    Console.WriteLine($"Order processed. Quantity: {shop.Order.Quantity}, total: {shop.Order.Total:C}");
    shop.StartOrder();
}

static void RunSelfTest()
{
    var shop = new Shop();
    var invoker = new CommandInvoker();
    invoker.AddCommand(new AddProductCommand("Laptop", 1));
    invoker.AddCommand(new AddStockCommand("Laptop", -1));
    var macro = MacroStorage.Instance.CreateMacro(invoker.GetCommands());
    invoker.ExecuteCommands(shop);
    if (shop.Order.Total != 1200m || shop.GetProduct("Laptop").Stock != 9)
        throw new Exception("Execution failed.");
    shop.StartOrder();
    invoker.AddCommand(macro);
    invoker.ExecuteCommands(shop);
    if (shop.Order.Total != 1200m || shop.GetProduct("Laptop").Stock != 8)
        throw new Exception("Replay failed.");

    invoker.AddCommand(new AddProductCommand("Mouse", 1));
    invoker.AddCommand(new AddStockCommand("Mouse", -100));
    try
    {
        invoker.ExecuteCommands(shop);
        throw new Exception("Expected insufficient stock.");
    }
    catch (InvalidOperationException)
    {
        if (shop.Order.Total != 1200m || shop.GetProduct("Mouse").Stock != 40 || invoker.GetCommands().Count != 2)
            throw new Exception("Failed batch changed state.");
    }
    Console.WriteLine("Self-test passed.");
}
