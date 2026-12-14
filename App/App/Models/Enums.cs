namespace App.Models
{
    public enum UserType
    {
        Admin = 1,
        Adviser = 2,
        Student = 3
    }

    public enum EnrollmentStatus
    {
        Pending,
        InProgress,
        Completed,
        Failed
    }

    public enum PlanStatus
    {
        Approved,
        Declined
    }

    public enum RequisiteType
    {
        Prerequisite,
        Corequisite
    }
}
