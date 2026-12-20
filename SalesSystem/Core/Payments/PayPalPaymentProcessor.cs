using SalesSystem.Payments.Abstraction;

namespace SalesSystem.Core.Payments;

internal class PayPalPaymentProcessor : PaymentProcessor
{
    protected override IPaymentMethod CreatePaymentMethod() => new PayPalPaymentMethod();
}
