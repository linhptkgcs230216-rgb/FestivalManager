using FestivalManager.Model.Enums;

namespace FestivalManager.Model.Entities;

public sealed class Crew : Person
{
    // Crew records add pay and a weekly schedule to the shared contact details.
    public decimal HourlyRate { get; private set; }
    public EmploymentType EmploymentType { get; private set; }
    public int WeeklyHours { get; private set; }
    public override PersonRole Role => PersonRole.Crew;
    public override string Details => $"{EmploymentType}; {WeeklyHours} hours/week; {HourlyRate:0.00}/hour";

    public Crew(string name, string telephone, string email, decimal hourlyRate,
        EmploymentType employmentType, int weeklyHours, int personId = 0)
        : base(name, telephone, email, personId)
    {
        // Full-time and part-time hours use the separate limits from the brief.
        if (hourlyRate < 0) throw new ArgumentException("Hourly rate cannot be negative.");
        if (employmentType == EmploymentType.FullTime && weeklyHours is < 25 or > 40 ||
            employmentType == EmploymentType.PartTime && weeklyHours is < 1 or > 24)
            throw new ArgumentException("FullTime requires 25-40 hours; PartTime requires 1-24 hours.");
        HourlyRate = hourlyRate;
        EmploymentType = employmentType;
        WeeklyHours = weeklyHours;
    }
}
