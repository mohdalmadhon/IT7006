using System;
using System.Windows.Forms;
using App.Forms.Adviser;

namespace App.Models
{
    // A faculty adviser who manages advisees and reviews their course plans
    public class Adviser : User
    {
        public string AdviserId { get; set; }
        public Guid DepartmentId { get; set; }

        public override UserType Type
        {
            get { return UserType.Adviser; }
        }

        public override Form OpenDashboard()
        {
            return new AdviserDashboard(this);
        }
    }
}
