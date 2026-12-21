namespace App.Models
{
    // The three user roles
    public enum UserType
    {
        Admin = 1,
        Adviser = 2,
        Student = 3
    }

    // Status of an enrollment: completed, in progress, pending or failed
    public enum EnrollmentStatus
    {
        Pending,
        InProgress,
        Completed,
        Failed
    }

    // Adviser decision on a course plan: pending (no decision yet), approved or declined
    public enum PlanStatus
    {
        Approved,
        Declined
    }

    // Kind of requisite: prerequisite (PRE) or corequisite (CO)
    public enum RequisiteType
    {
        Prerequisite,
        Corequisite
    }
}
