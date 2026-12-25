namespace ChainOfResp.Core.Workflow;

public abstract class ApprovalHandler : IApprovalHandler
{
    private IApprovalHandler? next;

    public void SetNextHandler(IApprovalHandler next)
    {
        ArgumentNullException.ThrowIfNull(next);
        if (ReferenceEquals(this, next)) throw new ArgumentException("A handler cannot follow itself.", nameof(next));
        this.next = next;
    }

    public abstract ApprovalResult Process(VacationRequest request);

    protected ApprovalResult CallNext(VacationRequest request) =>
        next?.Process(request) ?? new(false, "Chain", "No approver is available for this request.");
}
