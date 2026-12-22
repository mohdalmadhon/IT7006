using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using App.Data.Repositories;
using App.Helpers;
using AdviserModel = App.Models.Adviser;
using StudentModel = App.Models.Student;

namespace App.Forms.Adviser
{
    /// <summary>
    /// Dashboard home (screen 10): plans waiting for review with a Review Plans button,
    /// a Reports card, and the adviser's students with their track.
    /// </summary>
    public class AdviserHomePage : UserControl
    {
        private readonly Action<AdviserSection> navigate;

        public AdviserHomePage(AdviserModel adviser, Action<AdviserSection> navigate)
        {
            this.navigate = navigate;
            BackColor = Theme.Background;

            AdviserDataRepository data = new AdviserDataRepository();
            List<StudentModel> advisees = data.GetAdvisees(adviser.AdviserId);
            Dictionary<Guid, string> tracks = data.GetTrackNames();
            int waiting = new CoursePlanRepository().GetPendingByAdviser(adviser.AdviserId).Count;

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                BackColor = Theme.Background
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 190f));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            layout.Controls.Add(ShortcutCard("Plans to review", waiting.ToString(),
                waiting == 1 ? "plan waiting for your decision" : "plans waiting for your decision",
                AdviserUi.PrimaryButton("REVIEW PLANS", 190), AdviserSection.ReviewPlans), 0, 0);
            layout.Controls.Add(ShortcutCard("Reports", null,
                "Progression report and advisee plan status report",
                AdviserUi.SecondaryButton("OPEN REPORTS", 190), AdviserSection.Reports), 1, 0);

            Control list;
            if (advisees.Count == 0)
            {
                list = AdviserUi.Message(AlertKind.Info, "No advisees yet",
                    "Students appear here once the administrator assigns them to you.");
            }
            else
            {
                DataGridView grid = AdviserUi.CreateGrid("Student", "Student ID", "Track", "Email");
                foreach (StudentModel student in advisees)
                {
                    string track;
                    tracks.TryGetValue(student.SpecializationId, out track);
                    grid.Rows.Add(student.GetFullName(), student.StudentId, track ?? "-", student.Email);
                }
                list = grid;
            }
            BrutalPanel listCard = AdviserUi.Card("Your advisees", list);
            layout.Controls.Add(listCard, 0, 1);
            layout.SetColumnSpan(listCard, 2);

            Controls.Add(layout);
        }

        // a card with a caption, an optional big number, a short note and a button that opens another screen
        private BrutalPanel ShortcutCard(string caption, string value, string note, BrutalButton button, AdviserSection opens)
        {
            Panel body = AdviserUi.Surface();
            Panel buttonRow = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Theme.Surface };
            button.Location = new Point(0, 8);
            // the dashboard disposes this page when it navigates, so don't do that inside the click
            button.Click += (sender, e) => BeginInvoke((Action)(() => navigate(opens)));
            buttonRow.Controls.Add(button);

            body.Controls.Add(buttonRow);
            body.Controls.Add(new Label
            {
                Text = note,
                Dock = DockStyle.Top,
                Height = 24,
                Font = Theme.Sans(9.5f),
                ForeColor = Theme.Sub,
                BackColor = Theme.Surface
            });
            if (value != null)
            {
                body.Controls.Add(new Label
                {
                    Text = value,
                    Dock = DockStyle.Top,
                    Height = 44,
                    Font = Theme.Heading(24f),
                    ForeColor = Theme.Main,
                    BackColor = Theme.Surface
                });
            }
            body.Controls.Add(AdviserUi.Caption(caption));
            return AdviserUi.Card(null, body);
        }
    }
}
