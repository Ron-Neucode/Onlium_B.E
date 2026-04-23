namespace Onlium.API.DTOs;

public class CreateApplicationRequest
{
    public string StudentType { get; set; } = string.Empty;
    public string ProgramCode { get; set; } = string.Empty;
    public int YearLevel { get; set; }
    public int Semester { get; set; }
    public string PreferredSchedule { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }

    public string? GuardianFirstName { get; set; }
    public string? GuardianLastName { get; set; }
    public string? GuardianRelationship { get; set; }
    public string? GuardianContactNumber { get; set; }
    public string? GuardianAddress { get; set; }
}