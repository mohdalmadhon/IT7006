using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using App.Data.Repositories;
using App.Forms.Common;
using App.Helpers;
using App.Models;
using AdviserModel = App.Models.Adviser;
using StudentModel = App.Models.Student;

namespace App.Forms.Admin
{
    /// <summary>
    /// Administrator home page: counts of users and courses, and items that need attention.
    /// </summary>
    public class AdminHomePage : DashboardPage
    {
        /// <summary>
        /// Builds the administrator home page. The stat cards and card buttons use navigate to open other pages.
        /// </summary>
        public AdminHomePage(Action<int> navigate)
        {
            List<User> users = new UserRepository().GetAll();
            List<StudentModel> students = users.OfType<StudentModel>().ToList();
            int advisers = users.OfType<AdviserModel>().Count();
            CourseRepository courseRepository = new CourseRepository();
            int courses = courseRepository.GetAll().Count;
            Semester next = new SemesterRepository().GetNext();
            int offered = courseRepository.GetOfferedCourses(next).Count;
            List<StudentModel> unassigned = students.Where(s => string.IsNullOrEmpty(s.AdviserId)).ToList();
            Dictionary<Guid, string> tracks = new SpecializationRepository().GetAll().ToDictionary(s => s.Id, s => s.Name);

            AddStats(
                Stat("STUDENTS", students.Count.ToString(), "active accounts", () => navigate(1)),
                Stat("ADVISERS", advisers.ToString(), "faculty", () => navigate(1)),
                Stat("COURSES", courses.ToString(), "in the catalog", () => navigate(2)),
                Stat("UNASSIGNED", unassigned.Count.ToString(), "students without an adviser", () => navigate(3)));

            CardPanel attentionCard = (CardPanel)BuildAttentionCard(unassigned.Count, next, offered);
            attentionCard.SetAction("OFFERINGS  →", () => navigate(4));
            CardPanel unassignedCard = (CardPanel)BuildUnassignedCard(unassigned, tracks);
            unassignedCard.SetAction("ASSIGN  →", () => navigate(3));
            AddColumns(45f, attentionCard, unassignedCard);
        }

        /// <summary>
        /// Builds the card listing things the administrator should look at, such as unassigned students.
        /// </summary>
        private static Control BuildAttentionCard(int unassignedCount, Semester next, int offered)
        {
            Panel body = new Panel { BackColor = Theme.Surface };

            AlertBox offerings = next == null
                ? Alert(AlertKind.Warning, "No upcoming semester", "Create the next semester so students can plan their courses.")
                : Alert(AlertKind.Info, next.Name + " offerings",
                    offered + (offered == 1 ? " course is" : " courses are") + " offered next semester.");

            AlertBox advisers = unassignedCount > 0
                ? Alert(AlertKind.Warning, unassignedCount + (unassignedCount == 1 ? " student has" : " students have") + " no adviser",
                    "They can't submit course plans until they are assigned.")
                : Alert(AlertKind.Info, "Every student has an adviser", "No assignments are needed right now.");

            body.Controls.Add(offerings);
            body.Controls.Add(Spacer(14));
            body.Controls.Add(advisers);
            return Card("Needs attention", body);
        }

        /// <summary>
        /// Builds the card listing students without an adviser.
        /// </summary>
        private static Control BuildUnassignedCard(List<StudentModel> unassigned, Dictionary<Guid, string> tracks)
        {
            DataGridView grid = GridStyle.Create("Student ID", "Name", "Track", "Email");
            GridStyle.UseMonoFont(grid, 0);
            grid.Columns[3].FillWeight = 140;
            foreach (StudentModel student in unassigned)
            {
                string track;
                if (!tracks.TryGetValue(student.SpecializationId, out track))
                {
                    track = "-";
                }
                grid.Rows.Add(student.StudentId, student.GetFullName(), track, student.Email);
            }
            return Card("Students without an adviser", grid);
        }
    }
}
