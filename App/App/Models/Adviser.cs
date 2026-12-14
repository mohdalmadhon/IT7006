using System;
using System.Windows.Forms;
using App.Forms.Common;

namespace App.Models
{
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
            return new HomeForm(this);
        }
    }
}
