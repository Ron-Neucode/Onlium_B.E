namespace Onlium.API.Models;

public class Curriculum : BaseEntity
{
    public string Program { get; set; } = string.Empty;
    public string YearLevel { get; set; } = string.Empty;
    public string Semester { get; set; } = string.Empty;

    public ICollection<Subject> Subjects { get; set; } = new List<Subject>();
}