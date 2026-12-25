namespace DecoratorPattern.Core;

public sealed class OrderProcessorExceptionHandlingDecorator(IOrderProcessor inner, Action<string> log) : IOrderProcessor
{
    public void Process(Order order)
    {
        try
        {
            inner.Process(order);
        }
        catch (Exception ex)
        {
            log($"Order processing failed: {ex.Message}");
            throw;
        }
    }
}
