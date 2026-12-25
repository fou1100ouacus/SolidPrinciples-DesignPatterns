namespace ChainOfResp.Core.Workflow;

public sealed class CEOApprovalHandler : ApprovalHandler
{
    public override ApprovalResult Process(VacationRequest request) =>
        request.Employee.JobTitle == JobTitle.CTO
            ? new(true, "CEO", "Request approved by CEO.")
            : CallNext(request);
}
