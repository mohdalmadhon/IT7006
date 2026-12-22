using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using App.Forms.Common;
using App.Helpers;
using AdviserModel = App.Models.Adviser;

namespace App.Forms.Adviser
{
    public enum AdviserSection
    {
        Home,
        Advisees,
        RecommendCourses,
        ReviewPlans,
        Reports
    }

    /// <summary>
    /// The adviser's main window (screen 10). The menu on the left opens each adviser screen in
    /// the content area. Implements IDashboard so ScaisContext returns to the login screen on log out.
    /// </summary>
    public class AdviserDashboard : Form, IDashboard
    {
        private readonly AdviserModel adviser;
        private readonly Label titleLabel = new Label();
        private readonly Label subtitleLabel = new Label();
        private readonly Panel content = new Panel();
        private readonly Dictionary<AdviserSection, BrutalButton> menu = new Dictionary<AdviserSection, BrutalButton>();

        public event EventHandler LogoutRequested;

        public AdviserDashboard(AdviserModel adviser)
        {
            this.adviser = adviser;

            Text = "SCAIS - Adviser";
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Theme.Background;
            Font = Theme.Sans(9.75f);
            ClientSize = new Size(1240, 780);
            MinimumSize = new Size(1060, 680);
            StartPosition = FormStartPosition.CenterScreen;

            // the top bar gets its full width before docking so the Log out button anchors to the right edge
            Panel topBar = new Panel { Size = new Size(ClientSize.Width, 100), Dock = DockStyle.Top, BackColor = Theme.Surface };
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(30, 16);
            titleLabel.Font = Theme.Heading(22f);
            titleLabel.ForeColor = Theme.Main;
            titleLabel.BackColor = Theme.Surface;
            subtitleLabel.AutoSize = true;
            subtitleLabel.Location = new Point(34, 64);
            subtitleLabel.Font = Theme.Mono(8.5f, FontStyle.Bold);
            subtitleLabel.ForeColor = Theme.Sub;
            subtitleLabel.BackColor = Theme.Surface;
            BrutalButton logoutButton = new BrutalButton
            {
                Text = "LOG OUT",
                FillColor = Theme.Danger,
                Size = new Size(136, 48),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            logoutButton.Location = new Point(ClientSize.Width - 30 - logoutButton.Width, 26);
            logoutButton.Click += LogoutButton_Click;
            topBar.Controls.Add(titleLabel);
            topBar.Controls.Add(subtitleLabel);
            topBar.Controls.Add(logoutButton);

            FlowLayoutPanel menuPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Left,
                Width = 236,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(18, 22, 12, 12),
                BackColor = Theme.Surface
            };
            AddMenuItem(menuPanel, AdviserSection.Home, "DASHBOARD");
            AddMenuItem(menuPanel, AdviserSection.Advisees, "MY ADVISEES");
            AddMenuItem(menuPanel, AdviserSection.RecommendCourses, "RECOMMEND COURSES");
            AddMenuItem(menuPanel, AdviserSection.ReviewPlans, "REVIEW PLANS");
            AddMenuItem(menuPanel, AdviserSection.Reports, "REPORTS");

            content.Dock = DockStyle.Fill;
            content.BackColor = Theme.Background;
            content.Padding = new Padding(24, 22, 10, 10);

            Controls.Add(content);
            Controls.Add(new Panel { Dock = DockStyle.Left, Width = 2, BackColor = Theme.Main });
            Controls.Add(menuPanel);
            Controls.Add(new Panel { Dock = DockStyle.Top, Height = 2, BackColor = Theme.Main });
            Controls.Add(topBar);

            Navigate(AdviserSection.Home);
        }

        /// <summary>
        /// Opens one adviser screen in the content area. Each screen loads fresh data when it opens.
        /// </summary>
        public void Navigate(AdviserSection section)
        {
            foreach (KeyValuePair<AdviserSection, BrutalButton> item in menu)
            {
                bool selected = item.Key == section;
                item.Value.FillColor = selected ? Theme.Accent : Theme.Surface;
                item.Value.TextColor = selected ? Color.White : Theme.Main;
            }

            string subtitle;
            titleLabel.Text = TitleOf(section, out subtitle);
            subtitleLabel.Text = (subtitle + "  ·  " + adviser.GetFullName() + "  ·  " + adviser.AdviserId).ToUpperInvariant();

            Control page;
            try
            {
                page = CreatePage(section);
            }
            catch (Exception ex) when (AdviserUi.IsDataError(ex))
            {
                page = AdviserUi.Card(null, AdviserUi.Message(AlertKind.Error, "Couldn't load this screen",
                    "Make sure SQL Server LocalDB is running and SCAIS.mdf is in the Database folder. " + ex.Message));
            }

            AdviserUi.ClearControls(content);
            page.Dock = DockStyle.Fill;
            content.Controls.Add(page);
        }

        private Control CreatePage(AdviserSection section)
        {
            switch (section)
            {
                case AdviserSection.Advisees:
                    return new MyAdviseesPage(adviser);
                case AdviserSection.RecommendCourses:
                    return new RecommendCoursesPage(adviser);
                case AdviserSection.ReviewPlans:
                    return new ReviewPlansPage(adviser);
                case AdviserSection.Reports:
                    return new ReportsPage(adviser);
                default:
                    return new AdviserHomePage(adviser, Navigate);
            }
        }

        private static string TitleOf(AdviserSection section, out string subtitle)
        {
            switch (section)
            {
                case AdviserSection.Advisees:
                    subtitle = "Students assigned to you";
                    return "My Advisees";
                case AdviserSection.RecommendCourses:
                    subtitle = "Courses an advisee can take";
                    return "Recommend Courses";
                case AdviserSection.ReviewPlans:
                    subtitle = "Course plans submitted by your advisees";
                    return "Review Plans";
                case AdviserSection.Reports:
                    subtitle = "Progression and plan status reports";
                    return "Reports";
                default:
                    subtitle = "Adviser";
                    return "Adviser Dashboard";
            }
        }

        private void AddMenuItem(FlowLayoutPanel menuPanel, AdviserSection section, string text)
        {
            BrutalButton button = AdviserUi.SecondaryButton(text, 200);
            button.Font = Theme.Mono(9f, FontStyle.Bold);
            button.Margin = new Padding(0, 0, 0, 12);
            button.Click += (sender, e) => Navigate(section);
            menu[section] = button;
            menuPanel.Controls.Add(button);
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
