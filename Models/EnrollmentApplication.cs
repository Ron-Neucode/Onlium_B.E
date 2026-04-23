namespace Onlium.API.Models;

public class EnrollmentApplication : BaseEntity
{
    public Guid StudentProfileId { get; set; }
    public StudentProfile StudentProfile { get; set; } = null!;

    public StudentType StudentType { get; set; }
    public string Program { get; set; } = string.Empty;
    public string PreferredSchedule { get; set; } = string.Empty; // morning, afternoon, evening
    public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Pending;

    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string MiddleName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }

    public DateTime? SubmittedAtUtc { get; set; }
    public DateTime? ReviewedAtUtc { get; set; }
    public Guid? ReviewedByUserId { get; set; }
    public string? ReviewNotes { get; set; }

    public ICollection<EnrollmentRequirement> Requirements { get; set; } = new List<EnrollmentRequirement>();
}