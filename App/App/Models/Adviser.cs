using System;
using System.Windows.Forms;
using App.Forms.Adviser;

namespace App.Models
{
    /// <summary>
    /// A faculty adviser who manages advisees and reviews their course plans.
    /// </summary>
    public class Adviser : User
    {
        public string AdviserId { get; set; }
        public Guid DepartmentId { get; set; }

        public override UserType Type
        {
            get { return UserType.Adviser; }
        }

        /// <summary>
        /// Opens the adviser dashboard.
        /// </summary>
        public override Form OpenDashboard()
        {
            return new AdviserDashboard(this);
        }
    }
}
