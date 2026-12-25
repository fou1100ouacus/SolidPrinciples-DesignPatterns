namespace ChainOfResp.Core;

// Start is inclusive and end is exclusive.
public sealed record VacationRequest(Employee Employee, DateOnly StartDate, DateOnly EndDate)
{
    public int TotalDays => EndDate.DayNumber - StartDate.DayNumber;
}
