# Builder Pattern — HR Salary Calculator

Standalone .NET 10 console example of a fluent builder.

## Run

```powershell
dotnet run --project BuilderPattern_HRSystem
```

Choose the bonus, taxes, education package and transportation options, then select 0 to build the calculator and calculate the sample employee's salary. Options 5 and 6 toggle simulated payslip and general ledger messages. Both are enabled by default. Q exits.

## Pattern roles

- `SalaryCalculatorBuilder` collects options through fluent methods and creates a calculator with `Build()`.
- `SalaryCalculator` is immutable after construction and calculates a `SalaryResult`.
- `Employee` supplies the basic salary and contact details.

Bonus and taxes are percentages of the basic salary. Net salary equals basic salary plus bonus and allowances, less taxes. Amounts are expressed in EGP. The example prints simulated notifications and ledger entries after calculation.

```csharp
var calculator = new SalaryCalculatorBuilder()
    .WithBonus(20)
    .WithTaxes(10)
    .WithEducationPackage(2000)
    .WithTransportation(1000)
    .SendPayslipToEmployee(true)
    .PostVoucherToGL(true)
    .Build();

var result = calculator.Calculate(new Employee("Alex Morgan", "alex@example.com", 50000));
```

## Verify

```powershell
dotnet run --project BuilderPattern_HRSystem -- --self-test
```
