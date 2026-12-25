namespace ChainOfResp.Core.Workflow;

public sealed class TeamLeaderApprovalHandler : ApprovalHandler
{
    public override ApprovalResult Process(VacationRequest request) =>
        request.Employee.JobTitle == JobTitle.Developer && request.TotalDays <= 3
            ? new(true, "Team Leader", "Developer request of up to 3 days approved.")
            : CallNext(request);
}
