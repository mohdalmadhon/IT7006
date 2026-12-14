using System;
using System.Windows.Forms;
using App.Models;
using App.Services;

namespace App.Forms.Common
{
    public partial class HomeForm : Form, IDashboard
    {
        private readonly User user;

        public event EventHandler LogoutRequested;

        public HomeForm(User user)
        {
            InitializeComponent();
            this.user = user;

            string role = RoleName(user.Type);
            string article = "aeiouAEIOU".IndexOf(role[0]) >= 0 ? "an" : "a";
            Text = "SCAIS - " + role;
            titleLabel.Text = "Welcome, " + user.FirstName;
            subtitleLabel.Text = (role + "  ·  " + user.Email).ToUpperInvariant();
            cardText.Text = "You are signed in as " + article + " " + role.ToLowerInvariant()
                + ". This screen will be replaced by the " + role.ToLowerInvariant() + " dashboard.";
            sessionLabel.Text = CurrentSession.Session == null
                ? string.Empty
                : "SESSION ACTIVE UNTIL " + CurrentSession.ExpiresAtLocal.ToString("ddd d MMM yyyy, h:mm tt").ToUpperInvariant();
        }

        public User CurrentUser
        {
            get { return user; }
        }

        private static string RoleName(UserType type)
        {
            switch (type)
            {
                case UserType.Admin:
                    return "Administrator";
                case UserType.Adviser:
                    return "Adviser";
                default:
                    return "Student";
            }
        }

        private void LogoutButton_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show(this,
                "You will be returned to the login screen.",
                "Log out?",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (answer == DialogResult.Yes)
            {
                LogoutRequested?.Invoke(this, EventArgs.Empty);
            }
        }
    }
}
