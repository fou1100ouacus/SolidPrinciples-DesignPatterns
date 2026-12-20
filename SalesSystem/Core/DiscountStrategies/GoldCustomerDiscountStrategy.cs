namespace SalesSystem.Core.DiscountStrategies;

internal class GoldCustomerDiscountStrategy : ICustomerDiscountStrategy
{
    public double CalculateDiscount(double totalPrice) => totalPrice >= 10000 ? 0.10 : 0;
}

