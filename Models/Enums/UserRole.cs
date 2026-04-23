namespace Onlium.API.Models;

public enum UserRole
{
    Admin = 1,
    Student = 2
}

public enum StudentType
{
    NewIncoming = 1,
    Transferee = 2,
    Continuing = 3
}

public enum EnrollmentStatus
{
    Pending = 1,
    UnderReview = 2,
    Approved = 3,
    Rejected = 4,
    PaymentRequired = 5,
    Completed = 6
}

public enum RequirementStatus
{
    Pending = 1,
    Approved = 2,
    Rejected = 3
}