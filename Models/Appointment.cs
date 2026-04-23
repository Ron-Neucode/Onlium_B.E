namespace Onlium.API.Models;

public class Appointment : BaseEntity
{
    public Guid EnrollmentApplicationId { get; set; }
    public EnrollmentApplication EnrollmentApplication { get; set; } = null!;

    public DateTime AppointmentDateUtc { get; set; }
    public string Purpose { get; set; } = "Payment";
    public string? Notes { get; set; }
}