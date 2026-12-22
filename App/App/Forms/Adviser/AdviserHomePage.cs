using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using App.Data.Repositories;
using App.Helpers;
using App.Models;
using AdviserModel = App.Models.Adviser;
using StudentModel = App.Models.Student;

namespace App.Forms.Adviser
{
    /// <summary>
    /// Task 10: the adviser dashboard home: how many plans are waiting for review (with a
    /// Review Plans button), a Reports card, and the list of advisees with their track.
    /// </summary>
    public class AdviserHomePage : UserControl
    {
        private readonly Action<AdviserSection> navigate;

        /// <param name="adviser">The signed-in adviser.</param>
        /// <param name="navigate">Opens another adviser screen.</param>
        public AdviserHomePage(AdviserModel adviser, Action<AdviserSection> navigate)
        {
            if (adviser == null)
            {
                throw new ArgumentNullException(nameof(adviser));
            }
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

            layout.Controls.Add(StatCard("Plans to review", waiting.ToString(),
                waiting == 1 ? "plan waiting for your decision" : "plans waiting for your decision",
                AdviserUi.PrimaryButton("REVIEW PLANS", 190), AdviserSection.ReviewPlans), 0, 0);
            layout.Controls.Add(StatCard("Reports", null,
                "Progression report and advisee plan status report",
                AdviserUi.SecondaryButton("OPEN REPORTS", 190), AdviserSection.Reports), 1, 0);

            DataGridView grid = AdviserUi.CreateGrid("Student", "Student ID", "Track", "Email");
            foreach (StudentModel student in advisees)
            {
                string track;
                if (!tracks.TryGetValue(student.SpecializationId, out track))
                {
                    track = "-";
                }
                grid.Rows.Add(student.GetFullName(), student.StudentId, track, student.Email);
            }
            Control list;
            if (advisees.Count == 0)
            {
                Panel empty = AdviserUi.Surface();
                empty.Controls.Add(AdviserUi.Alert(AlertKind.Info, "No advisees yet",
                    "Students appear here once the administrator assigns them to you."));
                grid.Dispose();
                list = empty;
            }
            else
            {
                list = grid;
            }
            BrutalPanel listCard = AdviserUi.Card("Your advisees", list);
            layout.Controls.Add(listCard, 0, 1);
            layout.SetColumnSpan(listCard, 2);

            Controls.Add(layout);
        }

        /// <summary>
        /// A card with a caption, a large number (left out when value is null), a short note and a
        /// button that opens a screen.
        /// </summary>
        private BrutalPanel StatCard(string caption, string value, string note, BrutalButton button, AdviserSection opens)
        {
            Panel body = AdviserUi.Surface();
            Label number = value == null ? null : new Label
            {
                Text = value,
                Dock = DockStyle.Top,
                Height = 44,
                Font = Theme.Heading(24f),
                ForeColor = Theme.Main,
                BackColor = Theme.Surface
            };
            Label noteLabel = new Label
            {
                Text = note,
                Dock = DockStyle.Top,
                Height = 24,
                Font = Theme.Sans(9.5f),
                ForeColor = Theme.Sub,
                BackColor = Theme.Surface
            };
            Panel buttonRow = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Theme.Surface };
            button.Location = new Point(0, 8);
            button.Click += (sender, e) =>
            {
                if (navigate != null)
                {
                    BeginInvoke((Action)(() => navigate(opens)));
                }
            };
            buttonRow.Controls.Add(button);

            // Docked controls are laid out in reverse order of adding: add from the bottom up.
            body.Controls.Add(buttonRow);
            body.Controls.Add(noteLabel);
            if (number != null)
            {
                body.Controls.Add(number);
            }
            body.Controls.Add(AdviserUi.Caption(caption));
            return AdviserUi.Card(null, body);
        }
    }
}
