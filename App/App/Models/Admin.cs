using System.Windows.Forms;
using App.Forms.Common;

namespace App.Models
{
    public class Admin : User
    {
        public override UserType Type
        {
            get { return UserType.Admin; }
        }

        public override Form OpenDashboard()
        {
            return new HomeForm(this);
        }
    }
}
