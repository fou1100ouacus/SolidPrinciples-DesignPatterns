# Decorator Pattern

Standalone .NET 10 console example of wrapping an order processor with additional behavior.

## Run

```powershell
dotnet run --project DecoratorPattern
```

The demo processes a valid order, handles an empty order and drains a queue.

## Pattern roles

- `IOrderProcessor` is the shared interface.
- `OrderProcessor` validates and processes an order with a short simulated delay.
- `OrderProcessorProfilingDecorator` measures elapsed time, including failed attempts.
- `OrderProcessorExceptionHandlingDecorator` logs errors and rethrows them to the caller.
- `OrderProcessorQueuingDecorator` captures orders in a FIFO queue and forwards them to the wrapped processor when `Drain()` is called.

Decorators can be composed. The example places profiling around exception handling, then wraps that chain in a queue. Queued orders are copied at enqueue time. If processing fails during draining, the failed order is removed and the remaining orders stay queued.

## Verify

```powershell
dotnet run --project DecoratorPattern -- --self-test
```
