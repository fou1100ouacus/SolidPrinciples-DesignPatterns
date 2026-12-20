namespace SalesSystem.Core.DiscountStrategies;

internal class SilverCustomerDiscountStrategy : ICustomerDiscountStrategy
{
    public double CalculateDiscount(double totalPrice) => totalPrice >= 10000 ? 0.05 : 0;
}

