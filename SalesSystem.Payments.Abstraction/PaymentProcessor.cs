namespace SalesSystem.Payments.Abstraction;

public abstract class PaymentProcessor
{
    public Payment ProcessPayment(int customerId, double amount)
    {
        var paymentMethod = CreatePaymentMethod();
        var payment = paymentMethod.Charge(customerId, amount);
        // Additional payment logging or invoicing can be added here.
        return payment;
    }

    protected abstract IPaymentMethod CreatePaymentMethod();
}
