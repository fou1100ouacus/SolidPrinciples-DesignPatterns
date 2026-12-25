namespace BuilderPattern_HRSystem;

public sealed class SalaryCalculatorBuilder
{
    private decimal taxPercentage;
    private decimal bonusPercentage;
    private decimal educationPackage;
    private decimal transportation;
    private bool sendPayslipToEmployee = true;
    private bool postResultsToGL = true;

    public SalaryCalculatorBuilder WithTaxes(decimal percentage)
    {
        taxPercentage = ValidatePercentage(percentage);
        return this;
    }

    public SalaryCalculatorBuilder WithBonus(decimal percentage)
    {
        bonusPercentage = ValidatePercentage(percentage);
        return this;
    }

    public SalaryCalculatorBuilder WithEducationPackage(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        educationPackage = amount;
        return this;
    }

    public SalaryCalculatorBuilder WithTransportation(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        transportation = amount;
        return this;
    }

    public SalaryCalculatorBuilder SendPayslipToEmployee(bool send)
    {
        sendPayslipToEmployee = send;
        return this;
    }

    public SalaryCalculatorBuilder PostVoucherToGL(bool post)
    {
        postResultsToGL = post;
        return this;
    }

    public SalaryCalculator Build() => new(taxPercentage, bonusPercentage, educationPackage,
        transportation, sendPayslipToEmployee, postResultsToGL);

    private static decimal ValidatePercentage(decimal percentage)
    {
        if (percentage is < 0 or > 100)
            throw new ArgumentOutOfRangeException(nameof(percentage), "Percentage must be between 0 and 100.");
        return percentage;
    }
}
