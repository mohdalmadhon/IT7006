using System;
using System.Drawing;
using System.Windows.Forms;
using App.Helpers;
using AdviserModel = App.Models.Adviser;

namespace App.Forms.Adviser
{
    /// <summary>
    /// Tasks 14 and 15: switches between the Progression Report and the Advisee Plan Status Report.
    /// </summary>
    public class ReportsPage : UserControl
    {
        private readonly AdviserModel adviser;
        private readonly Panel host = new Panel();
        private readonly BrutalButton progressionButton = AdviserUi.PrimaryButton("PROGRESSION REPORT", 230);
        private readonly BrutalButton planStatusButton = AdviserUi.SecondaryButton("ADVISEE PLAN STATUS", 230);
        private Control view;

        public ReportsPage(AdviserModel adviser)
        {
            if (adviser == null)
            {
                throw new ArgumentNullException(nameof(adviser));
            }
            this.adviser = adviser;
            BackColor = Theme.Background;

            progressionButton.Click += (sender, e) => BeginInvoke((Action)(() => ShowReport(0)));
            planStatusButton.Click += (sender, e) => BeginInvoke((Action)(() => ShowReport(1)));

            FlowLayoutPanel toolbar = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 62,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Theme.Background
            };
            foreach (BrutalButton button in new[] { progressionButton, planStatusButton })
            {
                button.BackColor = Theme.Background;
                button.Margin = new Padding(0, 0, 12, 0);
                toolbar.Controls.Add(button);
            }

            host.Dock = DockStyle.Fill;
            host.BackColor = Theme.Background;

            // Docked controls are laid out in reverse order of adding: fill first, then the toolbar.
            Controls.Add(host);
            Controls.Add(toolbar);

            ShowReport(0);
        }

        /// <summary>
        /// Shows the Progression Report (0) or the Advisee Plan Status Report (1).
        /// </summary>
        private void ShowReport(int index)
        {
            SelectButton(progressionButton, index == 0);
            SelectButton(planStatusButton, index == 1);

            Control next;
            try
            {
                next = index == 0
                    ? (Control)new ProgressionReportPage(adviser)
                    : new PlanStatusReportPage(adviser);
            }
            catch (Exception ex) when (AdviserUi.IsDataError(ex))
            {
                Panel body = AdviserUi.Surface();
                body.Controls.Add(AdviserUi.Alert(AlertKind.Error, "Couldn't load the report",
                    "Make sure SQL Server LocalDB is running and try again. " + ex.Message));
                next = AdviserUi.Card(null, body);
            }

            if (view != null)
            {
                host.Controls.Remove(view);
                view.Dispose();
            }
            view = next;
            view.Dock = DockStyle.Fill;
            host.Controls.Add(view);
        }

        private static void SelectButton(BrutalButton button, bool selected)
        {
            button.FillColor = selected ? Theme.Accent : Theme.Surface;
            button.TextColor = selected ? Color.White : Theme.Main;
        }
    }
}
