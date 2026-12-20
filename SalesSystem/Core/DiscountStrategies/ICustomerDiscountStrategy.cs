namespace SalesSystem.Core.DiscountStrategies;

internal interface ICustomerDiscountStrategy
{
    // Returns a rate, such as 0.10 for 10%.
    double CalculateDiscount(double totalPrice);
}

