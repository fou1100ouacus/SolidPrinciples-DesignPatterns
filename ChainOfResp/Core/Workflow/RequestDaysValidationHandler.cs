namespace ChainOfResp.Core.Workflow;

public sealed class RequestDaysValidationHandler(DateOnly today) : ApprovalHandler
{
    public override ApprovalResult Process(VacationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (request.Employee is null) return new(false, "Validation", "Employee is required.");
        if (request.Employee.IsTerminated) return new(false, "Validation", "Employee is terminated.");
        if (request.StartDate < today) return new(false, "Validation", "Start date cannot be in the past.");
        if (request.TotalDays <= 0) return new(false, "Validation", "End date must follow start date.");
        return CallNext(request);
    }
}
