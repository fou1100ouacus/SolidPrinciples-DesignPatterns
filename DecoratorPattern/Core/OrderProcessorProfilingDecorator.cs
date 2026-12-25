using System.Diagnostics;

namespace DecoratorPattern.Core;

public sealed class OrderProcessorProfilingDecorator(IOrderProcessor inner, Action<string> log) : IOrderProcessor
{
    public void Process(Order order)
    {
        var timer = Stopwatch.StartNew();
        try
        {
            inner.Process(order);
        }
        finally
        {
            timer.Stop();
            log($"Processing time: {timer.Elapsed.TotalMilliseconds:N2} ms.");
        }
    }
}
