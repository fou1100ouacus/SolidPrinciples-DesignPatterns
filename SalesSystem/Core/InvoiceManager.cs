using SalesSystem.Core.DiscountStrategies;

namespace SalesSystem.Core;

internal class InvoiceManager
{
    private ICustomerDiscountStrategy _customerDiscountStrategy = new NullDiscountStrategy();

    public void SetDiscountStrategy(ICustomerDiscountStrategy strategy)
    {
        _customerDiscountStrategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
    }

    public Invoice CreateInvoice(Customer customer, double quantity, double unitPrice)
    {
        var invoice = new Invoice
        {
            Customer = customer,
            Lines = new[] { new InvoiceLine { Quantity = quantity, UnitPrice = unitPrice } }
        };

        invoice.DiscountPercentage = _customerDiscountStrategy.CalculateDiscount(invoice.TotalPrice);
        return invoice;
    }
}

