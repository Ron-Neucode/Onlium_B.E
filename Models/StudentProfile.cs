namespace Onlium.API.Models;

public class StudentProfile : BaseEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public StudentType StudentType { get; set; }
    public string? Program { get; set; }
    public string? YearLevel { get; set; }
    public string? Department { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public DateTime? BirthDate { get; set; }
    public string? ProfilePicturePath { get; set; }

    public ICollection<EnrollmentApplication> Enrollments { get; set; } = new List<EnrollmentApplication>();
}