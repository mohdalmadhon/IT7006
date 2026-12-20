using System;
using System.Windows.Forms;
using App.Forms.Student;

namespace App.Models
{
    /// <summary>
    /// A student (advisee) with a declared specialization and an optional adviser.
    /// </summary>
    public class Student : User
    {
        public string StudentId { get; set; }
        public Guid SpecializationId { get; set; }
        public string AdviserId { get; set; }

        public override UserType Type
        {
            get { return UserType.Student; }
        }

        /// <summary>
        /// Opens the student dashboard.
        /// </summary>
        public override Form OpenDashboard()
        {
            return new StudentDashboard(this);
        }
    }
}
