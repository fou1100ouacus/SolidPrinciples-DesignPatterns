namespace ChainOfResp.Core.Workflow;

public sealed record ApprovalResult(bool Approved, string HandledBy, string Message);

public interface IApprovalHandler
{
    void SetNextHandler(IApprovalHandler next);
    ApprovalResult Process(VacationRequest request);
}
