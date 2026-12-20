using SalesSystem.Payments.Abstraction;

namespace SalesSystem.Core.ShoppingCarts;

internal abstract class ShoppingCart
{
    private readonly List<InvoiceLine> _lines = new();

    public void AddItem(int itemId, double quantity, double unitPrice)
    {
        _lines.Add(new InvoiceLine { ItemId = itemId, Quantity = quantity, UnitPrice = unitPrice });
    }

    // The template fixes the order of the checkout steps.
    public Invoice Checkout(Customer customer, PaymentProcessor paymentProcessor)
    {
        var invoice = new Invoice { Customer = customer, Lines = _lines.ToArray() };
        ApplyTaxes(invoice);
        ApplyDiscount(invoice);
        ProcessPayment(invoice, paymentProcessor);
        return invoice;
    }

    private static void ApplyTaxes(Invoice invoice)
    {
        invoice.Taxes = invoice.TotalPrice * 0.15;
    }

    protected abstract void ApplyDiscount(Invoice invoice);

    private void ProcessPayment(Invoice invoice, PaymentProcessor paymentProcessor)
    {
        Console.WriteLine($"({GetType().Name}) Invoice created for {invoice.Customer.Name} with net price: {invoice.NetPrice:N2}");
        var payment = paymentProcessor.ProcessPayment(invoice.Customer.Id, invoice.NetPrice);
        Console.WriteLine($"Customer charged {payment.ChargedAmount:N2}. Payment reference: {payment.ReferenceNumber}");
    }
}

