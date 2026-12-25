namespace DecoratorPattern.Core;

public sealed class OrderProcessor(Action<string> log) : IOrderProcessor
{
    public void Process(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);
        if (order.Lines.Count == 0)
            throw new InvalidOperationException("Order is empty.");

        // Simulate a small amount of processing work.
        Thread.Sleep(50);
        log($"Order processed. Total: {order.Total:N2}");
    }
}
