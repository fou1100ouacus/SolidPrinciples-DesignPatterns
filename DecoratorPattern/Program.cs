using DecoratorPattern.Core;

if (args.Contains("--self-test"))
{
    RunSelfTest();
    return;
}

Action<string> log = Console.WriteLine;
var order = new Order();
order.AddLine(1, 5, 1000);
order.AddLine(2, 3, 2500);
order.AddLine(3, 4, 1200);

IOrderProcessor processor = new OrderProcessor(log);
processor = new OrderProcessorExceptionHandlingDecorator(processor, log);
processor = new OrderProcessorProfilingDecorator(processor, log);

Console.WriteLine("Processing a valid order");
processor.Process(order);

Console.WriteLine("\nProcessing an empty order");
try
{
    processor.Process(new Order());
}
catch (InvalidOperationException)
{
    Console.WriteLine("The caller received the error.");
}

Console.WriteLine("\nQueuing an order");
var queue = new OrderProcessorQueuingDecorator(processor, log);
queue.Process(order);
Console.WriteLine($"Pending orders: {queue.PendingCount}");
Console.WriteLine("Draining queue");
queue.Drain();

static void RunSelfTest()
{
    var messages = new List<string>();
    var probe = new ProbeProcessor();
    IOrderProcessor processor = new OrderProcessorProfilingDecorator(
        new OrderProcessorExceptionHandlingDecorator(probe, messages.Add), messages.Add);
    var queue = new OrderProcessorQueuingDecorator(processor, messages.Add);
    var order = new Order();
    order.AddLine(1, 2, 10);
    queue.Process(order);
    order.AddLine(2, 1, 5);
    if (probe.Calls != 0 || queue.PendingCount != 1) throw new Exception("Queue failed.");
    queue.Drain();
    if (probe.Calls != 1 || probe.LastTotal != 20 || queue.PendingCount != 0)
        throw new Exception("Drain or snapshot failed.");
    try
    {
        processor.Process(new Order());
        throw new Exception("Expected an error.");
    }
    catch (InvalidOperationException)
    {
        if (!messages.Any(m => m.StartsWith("Order processing failed:")) ||
            !messages.Any(m => m.StartsWith("Processing time:")))
            throw new Exception("Decorator logging failed.");
    }
    Console.WriteLine("Self-test passed.");
}

sealed class ProbeProcessor : IOrderProcessor
{
    public int Calls { get; private set; }
    public decimal LastTotal { get; private set; }

    public void Process(Order order)
    {
        if (order.Lines.Count == 0) throw new InvalidOperationException("Order is empty.");
        Calls++;
        LastTotal = order.Total;
    }
}
