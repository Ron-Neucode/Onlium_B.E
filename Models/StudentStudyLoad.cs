namespace Onlium.API.Models;

public class StudentStudyLoad : BaseEntity
{
    public Guid StudentProfileId { get; set; }
    public Guid CurriculumId { get; set; }

    public StudentProfile StudentProfile { get; set; } = null!;
    public Curriculum Curriculum { get; set; } = null!;
}