using BuilderPattern_HRSystem;

if (args.Contains("--self-test"))
{
    RunSelfTest();
    return;
}

var employee = new Employee("Alex Morgan", "alex@example.com", 50000m);
var builder = new SalaryCalculatorBuilder();
var sendPayslip = true;
var postVoucher = true;

while (true)
{
    Console.WriteLine($"""

        Salary Calculator Builder
        1. Set 20% bonus
        2. Set 10% taxes
        3. Add 2,000 EGP education package
        4. Add 1,000 EGP transportation
        5. Toggle payslip notification (currently {sendPayslip})
        6. Toggle general ledger posting (currently {postVoucher})
        0. Build and calculate
        Q. Quit
        """);
    Console.Write("Choice: ");
    var choice = Console.ReadLine()?.Trim();
    if (choice is null || choice.Equals("q", StringComparison.OrdinalIgnoreCase)) break;

    switch (choice)
    {
        case "1": builder.WithBonus(20); break;
        case "2": builder.WithTaxes(10); break;
        case "3": builder.WithEducationPackage(2000); break;
        case "4": builder.WithTransportation(1000); break;
        case "5": builder.SendPayslipToEmployee(sendPayslip = !sendPayslip); break;
        case "6": builder.PostVoucherToGL(postVoucher = !postVoucher); break;
        case "0":
            var calculator = builder.Build();
            var result = calculator.Calculate(employee);
            Console.WriteLine($"Employee: {employee.Name}");
            Console.WriteLine($"Basic salary: {result.BasicSalary:N2} EGP");
            Console.WriteLine($"Bonus: {result.Bonus:N2} EGP");
            Console.WriteLine($"Taxes: {result.Taxes:N2} EGP");
            Console.WriteLine($"Education: {result.EducationPackage:N2} EGP");
            Console.WriteLine($"Transportation: {result.Transportation:N2} EGP");
            Console.WriteLine($"Net salary: {result.NetSalary:N2} EGP");
            if (calculator.SendPayslipToEmployee)
                Console.WriteLine($"[Simulated] Payslip sent to {employee.Email}.");
            if (calculator.PostResultsToGL)
                Console.WriteLine($"[Simulated] Voucher of {result.NetSalary:N2} EGP posted to GL.");
            builder = new SalaryCalculatorBuilder();
            sendPayslip = postVoucher = true;
            break;
        default:
            Console.WriteLine("Unknown choice.");
            break;
    }
}

static void RunSelfTest()
{
    var employee = new Employee("Test", "test@example.com", 50000m);
    var builder = new SalaryCalculatorBuilder()
        .WithBonus(20).WithTaxes(10)
        .WithEducationPackage(2000).WithTransportation(1000)
        .SendPayslipToEmployee(false).PostVoucherToGL(true);
    var calculator = builder.Build();
    if (calculator.Calculate(employee).NetSalary != 58000m || calculator.SendPayslipToEmployee || !calculator.PostResultsToGL)
        throw new Exception("Calculation or options failed.");
    builder.WithBonus(0);
    if (calculator.Calculate(employee).NetSalary != 58000m)
        throw new Exception("A built calculator changed with its builder.");
    if (new SalaryCalculatorBuilder().Build().Calculate(employee).NetSalary != 50000m)
        throw new Exception("Default calculation failed.");
    try
    {
        builder.WithTaxes(101);
        throw new Exception("Invalid percentage accepted.");
    }
    catch (ArgumentOutOfRangeException) { }
    Console.WriteLine("Self-test passed.");
}
