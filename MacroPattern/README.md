# Macro Pattern

Standalone .NET 10 console project demonstrating a reusable macro command.

## Run

```powershell
dotnet run --project MacroPattern
```

Queue products using 1–3, save the queue with 4, and process the order with 0. Choose 5 and enter the saved ID to replay the macro into a new order. Use 6 to inspect stock and 7 to clear the queue. Q exits.

## Structure

- `ICommand` defines an executable operation.
- `AddProductCommand` and `AddStockCommand` perform individual operations.
- `Macro` implements ICommand and executes its captured commands in order.
- `MacroStorage` stores macros by ID and creation time in memory.
- `CommandInvoker` executes a batch against a copy of the shop and commits the result on success. Failed batches remain queued.

The supplied commands are immutable records and refer to products by name, allowing replay against the current shop. Macros and inventory reset when the process exits.

## Verification

```powershell
dotnet run --project MacroPattern -- --self-test
```

The check covers execution, replay and failed-batch isolation. No external packages are required.
