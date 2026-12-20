using SalesSystem.Payments.Abstraction;

namespace SalesSystem.Core.Payments;

internal class VisaPaymentProcessor : PaymentProcessor
{
    protected override IPaymentMethod CreatePaymentMethod() => new VisaPaymentMethod();
}
