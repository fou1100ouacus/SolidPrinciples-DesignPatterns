namespace SalesSystem.Core.ShoppingCarts;

internal class InStoreShoppingCart : ShoppingCart
{
    protected override void ApplyDiscount(Invoice invoice)
    {
        var factory = new CustomerDiscountStrategyFactory();
        var strategy = factory.CreateCustomerDiscountStrategy(invoice.Customer.Category);
        invoice.DiscountPercentage = strategy.CalculateDiscount(invoice.TotalPrice);
    }
}

