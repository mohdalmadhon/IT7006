using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using App.Forms.Common;
using App.Helpers;
using AdviserModel = App.Models.Adviser;

namespace App.Forms.Adviser
{
    /// <summary>
    /// The sections of the adviser dashboard, in menu order.
    /// </summary>
    public enum AdviserSection
    {
        Home,
        Advisees,
        RecommendCourses,
        ReviewPlans,
        Reports
    }

    /// <summary>
    /// Task 10: the adviser's main window. A menu on the left opens each adviser screen
    /// in the content area; the top bar shows the screen title and the Log out button.
    /// Implements IDashboard so ScaisContext can return to the login screen on log out.
    /// </summary>
    public class AdviserDashboard : Form, IDashboard
    {
        private readonly AdviserModel adviser;
        private readonly Label titleLabel = new Label();
        private readonly Label subtitleLabel = new Label();
        private readonly Panel content = new Panel();
        private readonly Dictionary<AdviserSection, BrutalButton> menu = new Dictionary<AdviserSection, BrutalButton>();
        private Control page;

        public event EventHandler LogoutRequested;

        public AdviserDashboard(AdviserModel adviser)
        {
            if (adviser == null)
            {
                throw new ArgumentNullException(nameof(adviser));
            }
            this.adviser = adviser;

            Text = "SCAIS - Adviser";
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Theme.Background;
            Font = Theme.Sans(9.75f);
            ClientSize = new Size(1240, 780);
            MinimumSize = new Size(1060, 680);
            StartPosition = FormStartPosition.CenterScreen;

            // Top bar, styled like the existing home screen.
            // Sized to the window before docking so the Log out button's right anchor is measured correctly.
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
                Text = "↪  LOG OUT",
                FillColor = Theme.Danger,
                Size = new Size(136, 48),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            logoutButton.Location = new Point(ClientSize.Width - 30 - logoutButton.Width, 26);
            logoutButton.Click += LogoutButton_Click;
            topBar.Controls.Add(titleLabel);
            topBar.Controls.Add(subtitleLabel);
            topBar.Controls.Add(logoutButton);
            Panel divider = new Panel { Dock = DockStyle.Top, Height = 2, BackColor = Theme.Main };

            // Menu on the left.
            FlowLayoutPanel menuPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Left,
                Width = 236,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(18, 22, 12, 12),
                BackColor = Theme.Surface
            };
            AddMenuItem(menuPanel, AdviserSection.Home, "⌂  DASHBOARD");
            AddMenuItem(menuPanel, AdviserSection.Advisees, "MY ADVISEES");
            AddMenuItem(menuPanel, AdviserSection.RecommendCourses, "RECOMMEND COURSES");
            AddMenuItem(menuPanel, AdviserSection.ReviewPlans, "REVIEW PLANS");
            AddMenuItem(menuPanel, AdviserSection.Reports, "REPORTS");
            Panel menuBorder = new Panel { Dock = DockStyle.Left, Width = 2, BackColor = Theme.Main };

            content.Dock = DockStyle.Fill;
            content.BackColor = Theme.Background;
            content.Padding = new Padding(24, 22, 10, 10);

            // Docked controls are laid out in reverse order of adding: fill first, then the edges.
            Controls.Add(content);
            Controls.Add(menuBorder);
            Controls.Add(menuPanel);
            Controls.Add(divider);
            Controls.Add(topBar);

            Navigate(AdviserSection.Home);
        }

        /// <summary>
        /// Opens one adviser screen in the content area.
        /// </summary>
        public void Navigate(AdviserSection section)
        {
            foreach (KeyValuePair<AdviserSection, BrutalButton> item in menu)
            {
                bool selected = item.Key == section;
                item.Value.FillColor = selected ? Theme.Accent : Theme.Surface;
                item.Value.TextColor = selected ? Color.White : Theme.Main;
            }

            string title;
            string subtitle;
            Describe(section, out title, out subtitle);
            titleLabel.Text = title;
            subtitleLabel.Text = (subtitle + "  ·  " + adviser.GetFullName() + "  ·  " + adviser.AdviserId).ToUpperInvariant();

            Control next;
            try
            {
                next = CreatePage(section);
            }
            catch (Exception ex) when (AdviserUi.IsDataError(ex))
            {
                Panel body = AdviserUi.Surface();
                body.Controls.Add(AdviserUi.Alert(AlertKind.Error, "Couldn't load this screen",
                    "Make sure SQL Server LocalDB is running and SCAIS.mdf is in the Database folder. " + ex.Message));
                next = AdviserUi.Card(null, body);
            }

            if (page != null)
            {
                content.Controls.Remove(page);
                page.Dispose();
            }
            page = next;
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

        private static void Describe(AdviserSection section, out string title, out string subtitle)
        {
            switch (section)
            {
                case AdviserSection.Advisees:
                    title = "My Advisees";
                    subtitle = "Students assigned to you";
                    break;
                case AdviserSection.RecommendCourses:
                    title = "Recommend Courses";
                    subtitle = "Courses an advisee can take";
                    break;
                case AdviserSection.ReviewPlans:
                    title = "Review Plans";
                    subtitle = "Course plans submitted by your advisees";
                    break;
                case AdviserSection.Reports:
                    title = "Reports";
                    subtitle = "Progression and plan status reports";
                    break;
                default:
                    title = "Adviser Dashboard";
                    subtitle = "Adviser";
                    break;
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
