namespace DecoratorPattern.Core;

public sealed class OrderProcessorQueuingDecorator(IOrderProcessor inner, Action<string> log) : IOrderProcessor
{
    private readonly Queue<Order> orders = new();
    public int PendingCount => orders.Count;

    public void Process(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);
        orders.Enqueue(order.Snapshot());
        log("Order queued.");
    }

    // A failed item is removed and the exception is propagated.
    public void Drain()
    {
        while (orders.Count > 0)
            inner.Process(orders.Dequeue());
    }
}
