using SalesSystem.Payments.Abstraction;

namespace SalesSystem.Core.Payments;

internal class PayPalPaymentMethod : IPaymentMethod
{
    public Payment Charge(int customerId, double amount)
    {
        return new Payment
        {
            CustomerId = customerId,
            ChargedAmount = amount + amount * 0.05,
            ReferenceNumber = Guid.NewGuid()
        };
    }
}
