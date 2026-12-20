namespace App.Models
{
    /// <summary>
    /// The three user roles. The values match the IDs in the users_type table.
    /// </summary>
    public enum UserType
    {
        Admin = 1,
        Adviser = 2,
        Student = 3
    }

    /// <summary>
    /// Status of an enrollment: completed, in progress, pending or failed.
    /// </summary>
    public enum EnrollmentStatus
    {
        Pending,
        InProgress,
        Completed,
        Failed
    }

    /// <summary>
    /// Adviser decision on a course plan: pending (no decision yet), approved or declined.
    /// </summary>
    public enum PlanStatus
    {
        Approved,
        Declined
    }

    /// <summary>
    /// Kind of requisite: prerequisite (PRE) or corequisite (CO).
    /// </summary>
    public enum RequisiteType
    {
        Prerequisite,
        Corequisite
    }
}
