using ChainOfResp.Core;
using ChainOfResp.Core.Workflow;

var today = DateOnly.FromDateTime(DateTime.Today);
var chain = ApprovalChain.Create(today);
var scenarios = new (JobTitle Role, int Days, bool Terminated)[]
{
    (JobTitle.Developer, 2, false),
    (JobTitle.Developer, 5, false),
    (JobTitle.TeamLeader, 4, false),
    (JobTitle.TechnicalManager, 5, false),
    (JobTitle.CTO, 7, false),
    (JobTitle.Developer, 0, false),
    (JobTitle.Developer, 2, true)
};

foreach (var (role, days, terminated) in scenarios)
{
    var employee = new Employee(1, "Alex Morgan", today.AddYears(-30), today.AddYears(-3), role, terminated);
    var start = today.AddDays(5);
    var request = new VacationRequest(employee, start, start.AddDays(days));
    var result = chain.Process(request);
    Console.WriteLine($"{role}, {days} days, terminated={terminated}: " +
        $"{(result.Approved ? "Approved" : "Rejected")} by {result.HandledBy} — {result.Message}");
}

if (args.Contains("--self-test"))
{
    var start = today.AddDays(1);
    foreach (var (role, days, approver) in new[]
    {
        (JobTitle.Developer, 3, "Team Leader"),
        (JobTitle.Developer, 4, "Technical Manager"),
        (JobTitle.TeamLeader, 1, "Technical Manager"),
        (JobTitle.TechnicalManager, 1, "CTO"),
        (JobTitle.CTO, 1, "CEO")
    })
    {
        var employee = new Employee(1, "Test", today.AddYears(-30), today.AddYears(-2), role);
        var result = chain.Process(new(employee, start, start.AddDays(days)));
        if (!result.Approved || result.HandledBy != approver)
            throw new Exception($"Unexpected result for {role}, {days} days.");
    }
    var developer = new Employee(1, "Test", today.AddYears(-30), today.AddYears(-2), JobTitle.Developer);
    if (chain.Process(new(developer, start, start)).Approved ||
        chain.Process(new(developer with { IsTerminated = true }, start, start.AddDays(1))).Approved ||
        chain.Process(new(developer, today.AddDays(-1), today)).Approved)
        throw new Exception("Invalid request approved.");
    Console.WriteLine("Self-test passed.");
}
