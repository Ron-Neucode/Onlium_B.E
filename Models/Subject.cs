namespace Onlium.API.Models;

public class Subject : BaseEntity
{
    public Guid CurriculumId { get; set; }
    public Curriculum Curriculum { get; set; } = null!;

    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Schedule { get; set; } = string.Empty;
    public string Instructor { get; set; } = string.Empty;
    public int Units { get; set; }
}