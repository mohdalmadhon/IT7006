using System.Windows.Forms;
using App.Forms.Admin;

namespace App.Models
{
    /// <summary>
    /// An administrator: maintains users, the course catalog, offerings and specializations.
    /// </summary>
    public class Admin : User
    {
        public override UserType Type
        {
            get { return UserType.Admin; }
        }

        /// <summary>
        /// Opens the administrator dashboard.
        /// </summary>
        public override Form OpenDashboard()
        {
            return new AdminDashboard(this);
        }
    }
}
