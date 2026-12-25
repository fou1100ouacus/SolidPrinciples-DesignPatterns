namespace ChainOfResp.Core.Workflow;

public sealed class CTOApprovalHandler : ApprovalHandler
{
    public override ApprovalResult Process(VacationRequest request) =>
        request.Employee.JobTitle == JobTitle.TechnicalManager
            ? new(true, "CTO", "Request approved by CTO.")
            : CallNext(request);
}
