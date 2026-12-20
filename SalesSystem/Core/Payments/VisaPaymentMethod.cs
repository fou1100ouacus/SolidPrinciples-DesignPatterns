using SalesSystem.Payments.Abstraction;

namespace SalesSystem.Core.Payments;

internal class VisaPaymentMethod : IPaymentMethod
{
    public Payment Charge(int customerId, double amount)
    {
        var commission = amount < 10000 ? amount * 0.02 : 0;
        return new Payment
        {
            CustomerId = customerId,
            ChargedAmount = amount + commission,
            ReferenceNumber = Guid.NewGuid()
        };
    }
}
