using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using App.Data.Repositories;
using App.Forms.Common;
using App.Helpers;
using App.Models;
using App.Rules;
using App.Services;
using AdviserModel = App.Models.Adviser;
using StudentModel = App.Models.Student;

namespace App.Forms.Adviser
{
    /// <summary>
    /// Recommends courses an advisee can take next semester, based on completed prerequisites and corequisites.
    /// </summary>
    public class RecommendCoursesPage : DashboardPage, IPageHeading
    {
        private readonly List<StudentModel> advisees;
        private readonly List<Semester> semesters;
        private readonly ILookup<string, Enrollment> enrollments;
        private readonly Dictionary<Guid, string> tracks;
        private readonly Dictionary<Guid, List<Course>> offeredCache = new Dictionary<Guid, List<Course>>();
        private readonly BrutalComboBox studentBox = new BrutalComboBox();
        private readonly BrutalComboBox semesterBox = new BrutalComboBox();
        private DataGridView eligibleGrid;
        private DataGridView blockedGrid;

        /// <summary>
        /// Builds the page with an advisee picker and the recommendation list.
        /// </summary>
        public RecommendCoursesPage(AdviserModel adviser)
        {
            advisees = new UserRepository().GetStudentsByAdviser(adviser.AdviserId);
            semesters = new SemesterRepository().GetAll().Where(s => s.StartDate.Date > DateTime.Today).ToList();
            tracks = new SpecializationRepository().GetAll().ToDictionary(s => s.Id, s => s.Name);
            HashSet<string> ids = new HashSet<string>(advisees.Select(a => a.StudentId));
            enrollments = new EnrollmentRepository().GetAll().Where(e => ids.Contains(e.StudentId)).ToLookup(e => e.StudentId);

            if (advisees.Count == 0 || semesters.Count == 0)
            {
                Panel empty = new Panel { BackColor = Theme.Surface };
                empty.Controls.Add(advisees.Count == 0
                    ? Alert(AlertKind.Info, "No advisees yet", "Recommendations appear once the administrator assigns students to you.")
                    : Alert(AlertKind.Info, "No upcoming semester yet", "The administrator hasn't opened the next semester."));
                AddFill(Card(null, empty));
                return;
            }

            studentBox.SetOptions(advisees.Select(s => new ListOption(s.GetFullName() + " (" + s.StudentId + ")", s)));
            semesterBox.SetOptions(semesters.Select(s => new ListOption(s.Name, s)));

            ToolbarPanel toolbar = new ToolbarPanel();
            toolbar.AddLeft(studentBox, 380);
            toolbar.AddLeft(semesterBox, 240);
            AddToolbar(toolbar);

            eligibleGrid = GridStyle.Create("Code", "Course", "Why");
            eligibleGrid.RowTemplate.Height = 46;
            GridStyle.UseMonoFont(eligibleGrid, 0);
            eligibleGrid.Columns[0].FillWeight = 55;
            eligibleGrid.Columns[1].FillWeight = 120;
            eligibleGrid.Columns[2].FillWeight = 170;
            GridStyle.ShowWhenEmpty(eligibleGrid, () => "Nothing this student can take yet");

            blockedGrid = GridStyle.Create("Code", "Blocked by");
            blockedGrid.RowTemplate.Height = 46;
            GridStyle.UseMonoFont(blockedGrid, 0);
            blockedGrid.Columns[0].FillWeight = 50;
            blockedGrid.Columns[1].FillWeight = 160;
            GridStyle.ShowWhenEmpty(blockedGrid, () => "No blocked courses");

            AddColumns(58f, Card("Recommended (eligible)", eligibleGrid), Card("Not eligible yet", blockedGrid));

            studentBox.SelectedIndexChanged += (sender, e) => TryRun("Load recommendations", Refill);
            semesterBox.SelectedIndexChanged += (sender, e) => TryRun("Load recommendations", Refill);
            Refill();
        }

        public string Heading
        {
            get { return null; }
        }

        public string Subtitle
        {
            get
            {
                Semester semester = semesterBox.SelectedValue as Semester;
                return "Eligible courses for an advisee" + (semester == null ? string.Empty : ", " + semester.Name);
            }
        }

        /// <summary>
        /// Recalculates and redisplays the recommendations for the selected advisee.
        /// </summary>
        private void Refill()
        {
            StudentModel student = studentBox.SelectedValue as StudentModel;
            Semester semester = semesterBox.SelectedValue as Semester;
            if (student == null || semester == null)
            {
                return;
            }

            List<Course> offered;
            if (!offeredCache.TryGetValue(semester.Id, out offered))
            {
                offered = new CourseRepository().GetOfferedCourses(semester);
                offeredCache[semester.Id] = offered;
            }

            PlanningData data = PlanningData.FromCourses(student, semester, enrollments[student.StudentId].ToList(), offered);
            string trackName;
            tracks.TryGetValue(student.SpecializationId, out trackName);

            eligibleGrid.Rows.Clear();
            foreach (EligibilityResult result in data.Eligible
                .OrderByDescending(r => data.Context.HasFailed(r.Course.Id))
                .ThenBy(r => r.Course.Code))
            {
                eligibleGrid.Rows.Add(result.Course.Code, result.Course.Name, data.RecommendationReason(result, trackName));
            }

            blockedGrid.Rows.Clear();
            foreach (EligibilityResult result in data.Blocked)
            {
                string blockedBy = string.Join(", ", result.Missing.Select(m => m.RequiredCourse.Code + " " + m.RequiredCourse.Name));
                blockedGrid.Rows.Add(result.Course.Code, blockedBy);
            }
            RefreshHeading();
        }
    }
}
