using System;
using System.Windows.Forms;
using App.Forms.Common;

namespace App.Models
{
    public class Student : User
    {
        public string StudentId { get; set; }
        public Guid SpecializationId { get; set; }
        public string AdviserId { get; set; }

        public override UserType Type
        {
            get { return UserType.Student; }
        }

        public override Form OpenDashboard()
        {
            return new HomeForm(this);
        }
    }
}
