namespace ChainOfResp.Core.Workflow;

public static class ApprovalChain
{
    public static IApprovalHandler Create(DateOnly today)
    {
        var validation = new RequestDaysValidationHandler(today);
        var teamLeader = new TeamLeaderApprovalHandler();
        var technicalManager = new TechnicalManagerApprovalHandler();
        var cto = new CTOApprovalHandler();
        var ceo = new CEOApprovalHandler();
        validation.SetNextHandler(teamLeader);
        teamLeader.SetNextHandler(technicalManager);
        technicalManager.SetNextHandler(cto);
        cto.SetNextHandler(ceo);
        return validation;
    }
}
