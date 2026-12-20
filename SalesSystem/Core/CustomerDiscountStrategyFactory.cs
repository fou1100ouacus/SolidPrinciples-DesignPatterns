using SalesSystem.Core.DiscountStrategies;

namespace SalesSystem.Core;

internal class CustomerDiscountStrategyFactory
{
    public ICustomerDiscountStrategy CreateCustomerDiscountStrategy(CustomerCategory category)
    {
        if (category == CustomerCategory.Silver)
            return new SilverCustomerDiscountStrategy();
        else if (category == CustomerCategory.Gold)
            return new GoldCustomerDiscountStrategy();
        return new NullDiscountStrategy();
    }
}

