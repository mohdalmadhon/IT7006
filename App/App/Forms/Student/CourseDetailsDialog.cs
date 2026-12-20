using System.Drawing;
using System.Linq;
using App.Forms.Common;
using App.Helpers;
using App.Models;
using App.Rules;
using App.Services;

namespace App.Forms.Student
{
    /// <summary>
    /// Shows why a course is eligible or blocked, with its prerequisites and corequisites.
    /// </summary>
    public class CourseDetailsDialog : BrutalDialog
    {
        /// <summary>
        /// Creates the dialog for one eligibility result.
        /// </summary>
        public CourseDetailsDialog(EligibilityResult result, PlanningData data, string trackName)
            : base(result.Course.Code + " " + result.Course.Name, string.Empty, 740)
        {
            PrimaryAction.Visible = false;
            SecondaryAction.Text = "CLOSE";

            Course course = result.Course;
            int left = 32;
            int width = ClientSize.Width - 64;

            InfoList info = new InfoList { Location = new Point(left, 20), Width = width };
            info.AddRow("Track", course.IsCore() ? "Core (every track)" : trackName);
            info.AddRow("Offered", data.Semester == null ? "-" : data.Semester.Name);
            info.AddRow("Prerequisites", data.PrerequisiteText(course));
            info.AddRow("Corequisite", PlanningData.CorequisiteText(course));
            info.AddRow("Status", result.IsEligible ? "Eligible" : "Blocked");
            Body.Controls.Add(info);
            int y = info.Bottom + 16;

            AlertBox alert = new AlertBox { Bounds = new Rectangle(left, y, width, 80) };
            if (result.IsEligible)
            {
                alert.Kind = AlertKind.Success;
                alert.Title = "You can take this course";
                alert.Details = data.Context.HasFailed(course.Id)
                    ? "You failed it before, so this would be a retake."
                    : "All prerequisites are completed.";
            }
            else
            {
                RequisiteCheck missing = result.Missing.FirstOrDefault();
                alert.Kind = AlertKind.Error;
                alert.Title = result.Missing.Count() > 1 ? "Missing prerequisites" : "Missing prerequisite";
                alert.Details = string.Join(" ", result.Missing.Select(m => m.Message));
                if (missing == null)
                {
                    alert.Details = result.Summary;
                }
            }
            Body.Controls.Add(alert);
            y = alert.Bottom + 12;

            string corequisites = string.Join(", ", course.GetCorequisites().Select(c => c.Code + " " + c.Name));
            if (corequisites.Length > 0)
            {
                AlertBox note = new AlertBox
                {
                    Kind = AlertKind.Warning,
                    Title = "Has a corequisite",
                    Details = corequisites + " must be in the same plan unless you've already taken it.",
                    Bounds = new Rectangle(left, y, width, 80)
                };
                Body.Controls.Add(note);
                y = note.Bottom + 12;
            }

            BodyHeight = y + 8;
        }
    }
}
