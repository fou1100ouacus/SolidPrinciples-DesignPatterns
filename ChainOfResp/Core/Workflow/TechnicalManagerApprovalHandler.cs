namespace ChainOfResp.Core.Workflow;

public sealed class TechnicalManagerApprovalHandler : ApprovalHandler
{
    public override ApprovalResult Process(VacationRequest request) =>
        request.Employee.JobTitle == JobTitle.TeamLeader ||
        (request.Employee.JobTitle == JobTitle.Developer && request.TotalDays > 3)
            ? new(true, "Technical Manager", "Request approved by Technical Manager.")
            : CallNext(request);
}
