namespace SalesSystem.Core.DiscountStrategies;

internal class NullDiscountStrategy : ICustomerDiscountStrategy
{
    public double CalculateDiscount(double totalPrice) => 0;
}

