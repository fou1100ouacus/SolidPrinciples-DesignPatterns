namespace BuilderPattern_HRSystem;

public sealed record SalaryResult(
    decimal BasicSalary,
    decimal Bonus,
    decimal Taxes,
    decimal EducationPackage,
    decimal Transportation,
    decimal NetSalary);

public sealed class SalaryCalculator
{
    public decimal TaxPercentage { get; }
    public decimal BonusPercentage { get; }
    public decimal EducationPackage { get; }
    public decimal Transportation { get; }
    public bool SendPayslipToEmployee { get; }
    public bool PostResultsToGL { get; }

    internal SalaryCalculator(decimal taxPercentage, decimal bonusPercentage,
        decimal educationPackage, decimal transportation, bool sendPayslipToEmployee, bool postResultsToGL)
    {
        TaxPercentage = taxPercentage;
        BonusPercentage = bonusPercentage;
        EducationPackage = educationPackage;
        Transportation = transportation;
        SendPayslipToEmployee = sendPayslipToEmployee;
        PostResultsToGL = postResultsToGL;
    }

    public SalaryResult Calculate(Employee employee)
    {
        ArgumentNullException.ThrowIfNull(employee);
        ArgumentOutOfRangeException.ThrowIfNegative(employee.BasicSalary);
        var bonus = decimal.Round(employee.BasicSalary * BonusPercentage / 100, 2);
        var taxes = decimal.Round(employee.BasicSalary * TaxPercentage / 100, 2);
        var net = employee.BasicSalary + bonus + EducationPackage + Transportation - taxes;
        return new(employee.BasicSalary, bonus, taxes, EducationPackage, Transportation, net);
    }
}
