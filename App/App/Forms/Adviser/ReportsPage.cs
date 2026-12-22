using System;
using System.Drawing;
using System.Windows.Forms;
using App.Helpers;
using AdviserModel = App.Models.Adviser;

namespace App.Forms.Adviser
{
    /// <summary>
    /// Reports screen: switches between the Progression Report (screen 14) and the
    /// Advisee Plan Status Report (screen 15).
    /// </summary>
    public class ReportsPage : UserControl
    {
        private readonly AdviserModel adviser;
        private readonly Panel host = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Background };
        private readonly BrutalButton progressionButton = AdviserUi.PrimaryButton("PROGRESSION REPORT", 230);
        private readonly BrutalButton planStatusButton = AdviserUi.SecondaryButton("ADVISEE PLAN STATUS", 230);

        public ReportsPage(AdviserModel adviser)
        {
            this.adviser = adviser;
            BackColor = Theme.Background;

            progressionButton.Click += (sender, e) => BeginInvoke((Action)(() => ShowReport(false)));
            planStatusButton.Click += (sender, e) => BeginInvoke((Action)(() => ShowReport(true)));

            FlowLayoutPanel toolbar = AdviserUi.Toolbar(62);
            foreach (BrutalButton button in new[] { progressionButton, planStatusButton })
            {
                button.BackColor = Theme.Background;
                button.Margin = new Padding(0, 0, 12, 0);
                toolbar.Controls.Add(button);
            }

            Controls.Add(host);
            Controls.Add(toolbar);

            ShowReport(false);
        }

        private void ShowReport(bool planStatus)
        {
            Highlight(progressionButton, !planStatus);
            Highlight(planStatusButton, planStatus);

            Control report;
            try
            {
                report = planStatus ? (Control)new PlanStatusReportPage(adviser) : new ProgressionReportPage(adviser);
            }
            catch (Exception ex) when (AdviserUi.IsDataError(ex))
            {
                report = AdviserUi.Card(null, AdviserUi.Message(AlertKind.Error, "Couldn't load the report",
                    "Make sure SQL Server LocalDB is running and try again. " + ex.Message));
            }

            AdviserUi.ClearControls(host);
            report.Dock = DockStyle.Fill;
            host.Controls.Add(report);
        }

        private static void Highlight(BrutalButton button, bool selected)
        {
            button.FillColor = selected ? Theme.Accent : Theme.Surface;
            button.TextColor = selected ? Color.White : Theme.Main;
        }
    }
}
