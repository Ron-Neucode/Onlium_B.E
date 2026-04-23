namespace Onlium.API.Models;

public class EnrollmentRequirement : BaseEntity
{
    public Guid EnrollmentApplicationId { get; set; }
    public EnrollmentApplication EnrollmentApplication { get; set; } = null!;

    public string RequirementName { get; set; } = string.Empty; // Report Card, Good Moral, PSA, etc.
    public string FilePath { get; set; } = string.Empty;
    public RequirementStatus Status { get; set; } = RequirementStatus.Pending;
    public string? RejectionReason { get; set; }
}