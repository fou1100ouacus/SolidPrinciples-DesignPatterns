namespace ChainOfResp.Core;

public enum JobTitle
{
    Developer,
    TeamLeader,
    TechnicalManager,
    CTO
}

public sealed record Employee(int Id, string Name, DateOnly DateOfBirth,
    DateOnly HireDate, JobTitle JobTitle, bool IsTerminated = false);
