# Chain of Responsibility

Standalone .NET 10 console example of vacation request approval.

## Run

```powershell
dotnet run --project ChainOfResp
dotnet run --project ChainOfResp -- --self-test
```

## Chain

The validation handler rejects terminated employees, past start dates and nonpositive durations. The start date is inclusive and the end date is exclusive.

Valid requests pass through these handlers in order.

1. Team Leader approves developer requests of up to three days.
2. Technical Manager approves longer developer requests and team leader requests.
3. CTO approves technical manager requests.
4. CEO approves CTO requests.

Each handler either returns a result or forwards the request to its successor. An unhandled request is rejected. `ApprovalChain.Create` wires the chain, and `IApprovalHandler` defines the common contract.

The console runs sample requests. The self-test additionally checks approval boundaries and invalid requests. The approval rules are illustrative.
