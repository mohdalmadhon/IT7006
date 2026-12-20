using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using App.Data.Repositories;
using App.Forms.Common;
using App.Helpers;
using App.Models;
using App.Services;
using AdviserModel = App.Models.Adviser;
using StudentModel = App.Models.Student;

namespace App.Forms.Adviser
{
    /// <summary>
    /// Lists the adviser's advisees and shows one advisee's record, track progress and plan.
    /// </summary>
    public class MyAdviseesPage : DashboardPage, IPageHeading
    {
        private readonly List<StudentModel> advisees;
        private readonly Dictionary<Guid, string> tracks;
        private readonly ILookup<string, Enrollment> enrollments;
        private readonly List<Course> allCourses;
        private readonly Dictionary<string, CoursePlan> nextPlans;
        private readonly Semester current;
        private readonly Semester next;
        private string searchText = string.Empty;
        private object trackFilter;

        /// <summary>
        /// Builds the page and shows the advisee list.
        /// </summary>
        public MyAdviseesPage(AdviserModel adviser)
        {
            advisees = new UserRepository().GetStudentsByAdviser(adviser.AdviserId);
            tracks = new SpecializationRepository().GetAll().ToDictionary(s => s.Id, s => s.Name);
            allCourses = new CourseRepository().GetAll();
            SemesterRepository semesterRepository = new SemesterRepository();
            current = semesterRepository.GetCurrent();
            next = semesterRepository.GetNext();

            HashSet<string> ids = new HashSet<string>(advisees.Select(a => a.StudentId));
            enrollments = new EnrollmentRepository().GetAll()
                .Where(e => ids.Contains(e.StudentId))
                .ToLookup(e => e.StudentId);

            nextPlans = new Dictionary<string, CoursePlan>();
            if (next != null)
            {
                foreach (CoursePlan plan in new CoursePlanRepository().GetAll()
                    .Where(p => p.Semester.Id == next.Id && ids.Contains(p.Student.StudentId))
                    .OrderBy(p => p.SubmittedAt))
                {
                    nextPlans[plan.Student.StudentId] = plan;
                }
            }

            ShowList();
        }

        public string Heading { get; private set; }

        public string Subtitle { get; private set; }

        /// <summary>
        /// Shows the list of advisees with a search box.
        /// </summary>
        private void ShowList()
        {
            ClearRows();
            Heading = "My Advisees";
            Subtitle = "Students assigned to you";

            BrutalTextBox searchBox = SearchBox("Search by name or ID");
            searchBox.Text = searchText;
            BrutalComboBox trackBox = new BrutalComboBox();
            List<ListOption> options = new List<ListOption> { new ListOption("All tracks", null) };
            options.AddRange(tracks.OrderBy(t => t.Value).Select(t => new ListOption(t.Value, t.Key)));
            trackBox.SetOptions(options);
            trackBox.SelectValue(trackFilter);

            ToolbarPanel toolbar = new ToolbarPanel();
            toolbar.AddLeft(searchBox, 420);
            toolbar.AddLeft(trackBox, 280);
            AddToolbar(toolbar);

            string planHeader = next == null ? "Next plan" : next.Name + " plan";
            DataGridView grid = GridStyle.Create("Student ID", "Name", "Track", "Completed", planHeader);
            grid.RowTemplate.Height = 48;
            GridStyle.UseMonoFont(grid, 0);
            GridStyle.UsePills(grid, 4);
            grid.Columns[1].FillWeight = 150;
            grid.Columns[3].FillWeight = 70;
            GridStyle.AddAction(grid, "OPEN", Theme.Surface, Theme.Main, 96, row =>
            {
                StudentModel student = GridStyle.TagOf<StudentModel>(row);
                if (student != null)
                {
                    BeginInvoke((Action)(() => ShowStudent(student)));
                }
            });
            GridStyle.ShowWhenEmpty(grid, () => advisees.Count == 0
                ? "No students are assigned to you yet"
                : "No advisees match your search");
            grid.CellDoubleClick += (sender, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    StudentModel student = GridStyle.TagOf<StudentModel>(grid.Rows[e.RowIndex]);
                    if (student != null)
                    {
                        BeginInvoke((Action)(() => ShowStudent(student)));
                    }
                }
            };
            AddFill(Card(null, grid));

            Action refill = () =>
            {
                grid.Rows.Clear();
                foreach (StudentModel student in advisees.Where(s =>
                    (trackFilter == null || Equals(s.SpecializationId, trackFilter))
                    && Matches(searchText, s.StudentId, s.GetFullName(), s.Email)))
                {
                    StudentProgress progress = ProgressOf(student);
                    int index = grid.Rows.Add(
                        student.StudentId,
                        student.GetFullName(),
                        TrackName(student),
                        progress.CompletedCount + " / " + progress.CurriculumCount,
                        PlanStatusText(student));
                    grid.Rows[index].Tag = student;
                }
            };

            searchBox.TextChanged += (sender, e) => { searchText = searchBox.Text; refill(); };
            trackBox.SelectedIndexChanged += (sender, e) => { trackFilter = trackBox.SelectedValue; refill(); };
            refill();
            RefreshHeading();
        }

        /// <summary>
        /// Shows one advisee's details: academic history, specialization progress and current plan.
        /// </summary>
        private void ShowStudent(StudentModel student)
        {
            ClearRows();
            StudentProgress progress = ProgressOf(student);
            List<Enrollment> history = enrollments[student.StudentId].ToList();

            Heading = student.GetFullName();
            Subtitle = student.StudentId + " · " + TrackName(student) + " track";

            BrutalButton back = SecondaryButton("←  BACK TO ADVISEES");
            back.Click += (sender, e) => BeginInvoke((Action)ShowList);
            ToolbarPanel toolbar = new ToolbarPanel();
            toolbar.AddLeft(back, 0);
            AddToolbar(toolbar);

            string failedNote = progress.Failed.Count == 0
                ? "none"
                : string.Join(", ", progress.Failed.Select(f => f.Course.Code).Distinct());
            AddStats(
                Stat("COMPLETED", progress.CompletedCount.ToString(), "of " + progress.CurriculumCount + " courses"),
                Stat("IN PROGRESS", progress.InProgressCount.ToString(), current == null ? "this semester" : current.Name),
                Stat("FAILED", progress.Failed.Count.ToString(), failedNote),
                Stat("TRACK PROGRESS", progress.Percent + "%", TrackName(student)));

            DataGridView grid = RecordGrid.Create();
            GridStyle.ShowWhenEmpty(grid, () => "No courses taken yet");
            RecordGrid.Fill(grid, history);
            AddFill(Card("Academic history", grid));
            RefreshHeading();
        }

        /// <summary>
        /// Calculates the advisee's progress through their specialization curriculum.
        /// </summary>
        private StudentProgress ProgressOf(StudentModel student)
        {
            return StudentProgress.Calculate(
                StudentProgress.CurriculumFor(student.SpecializationId, allCourses),
                enrollments[student.StudentId]);
        }

        /// <summary>
        /// Returns the name of the advisee's specialization.
        /// </summary>
        private string TrackName(StudentModel student)
        {
            string name;
            return tracks.TryGetValue(student.SpecializationId, out name) ? name : "-";
        }

        /// <summary>
        /// Returns a short text describing the advisee's plan for next semester.
        /// </summary>
        private string PlanStatusText(StudentModel student)
        {
            CoursePlan plan;
            if (next == null || !nextPlans.TryGetValue(student.StudentId, out plan))
            {
                return "NOT SUBMITTED";
            }
            if (plan.Status == PlanStatus.Approved)
            {
                return "APPROVED";
            }
            if (plan.Status == PlanStatus.Declined)
            {
                return "DECLINED";
            }
            return "SUBMITTED";
        }
    }
}
