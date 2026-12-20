using SalesSystem.Core;
using SalesSystem.Core.ShoppingCarts;
using SalesSystem.Core.Payments;
using SalesSystem.Payments.Abstraction;

var customers = new CustomerDataReader().GetCustomers().ToList();
var items = new ItemDataReader().GetItems().ToList();

while (true)
{
    Console.WriteLine("Customer list:");
    foreach (var customer in customers)
        Console.WriteLine($"{customer.Id}. {customer.Name} ({customer.Category})");

    Console.WriteLine("\nItem list:");
    foreach (var item in items)
        Console.WriteLine($"{item.Id}. {item.Name} ({item.UnitPrice:0.00})");

    Console.Write("\nEnter customer ID (0 to exit): ");
    var customerInput = Console.ReadLine();
    if (customerInput is null || customerInput == "0") break;
    if (!int.TryParse(customerInput, out var customerId) || customers.All(c => c.Id != customerId))
    {
        Console.WriteLine("Please choose a valid customer ID.\n");
        continue;
    }

    Console.Write("Select shopping cart type (Online | InStore): ");
    var cartType = Console.ReadLine();
    if (cartType is null) break;
    ShoppingCart cart;
    if (cartType.Equals("Online", StringComparison.OrdinalIgnoreCase))
        cart = new OnlineShoppingCart();
    else if (cartType.Equals("InStore", StringComparison.OrdinalIgnoreCase))
        cart = new InStoreShoppingCart();
    else
    {
        Console.WriteLine("Please enter Online or InStore.\n");
        continue;
    }

    var itemCount = 0;
    while (true)
    {
        Console.Write("Enter item ID (0 to complete the order): ");
        var itemInput = Console.ReadLine();
        if (itemInput is null) return;
        if (itemInput == "0") break;
        if (!int.TryParse(itemInput, out var itemId) || items.All(i => i.Id != itemId))
        {
            Console.WriteLine("Please choose a valid item ID.");
            continue;
        }

        Console.Write("Enter item quantity: ");
        var quantityInput = Console.ReadLine();
        if (quantityInput is null) return;
        var item = items.First(i => i.Id == itemId);
        if (!double.TryParse(quantityInput, out var quantity) || !double.IsFinite(quantity) || quantity <= 0 || !double.IsFinite(quantity * item.UnitPrice))
        {
            Console.WriteLine("Quantity must be a valid positive number.");
            continue;
        }

        cart.AddItem(itemId, quantity, item.UnitPrice);
        itemCount++;
    }

    if (itemCount == 0)
    {
        Console.WriteLine("No items added. Order canceled.\n");
        continue;
    }

    var selectedCustomer = customers.First(c => c.Id == customerId);
    Console.Write("Select payment gateway (Visa | PayPal): ");
    var gateway = Console.ReadLine();
    if (gateway is null) break;
    PaymentProcessor paymentProcessor;
    if (gateway.Equals("Visa", StringComparison.OrdinalIgnoreCase))
        paymentProcessor = new VisaPaymentProcessor();
    else if (gateway.Equals("PayPal", StringComparison.OrdinalIgnoreCase))
        paymentProcessor = new PayPalPaymentProcessor();
    else
    {
        Console.WriteLine("Please enter Visa or PayPal.\n");
        continue;
    }

    var invoice = cart.Checkout(selectedCustomer, paymentProcessor);
    Console.WriteLine($"Total: {invoice.TotalPrice:N2}");
    Console.WriteLine($"Discount ({invoice.DiscountPercentage:P0}): {invoice.DiscountAmount:N2}");
    Console.WriteLine($"Taxes (15%): {invoice.Taxes:N2}");
    Console.WriteLine($"Net price: {invoice.NetPrice:N2}");
    if (!Console.IsInputRedirected)
    {
        Console.WriteLine("Press any key to create another invoice.");
        Console.ReadKey(intercept: true);
    }
    Console.WriteLine("----------------------------------------\n");
}

