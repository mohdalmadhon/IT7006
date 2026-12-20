using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using App.Data.Repositories;
using App.Forms.Common;
using App.Helpers;
using App.Models;
using StudentModel = App.Models.Student;

namespace App.Forms.Student
{
    /// <summary>
    /// Shows the student's academic record: every course taken, with grade and status.
    /// </summary>
    public class AcademicRecordPage : DashboardPage
    {
        private readonly List<Enrollment> enrollments;
        private readonly BrutalTextBox searchBox;
        private readonly BrutalComboBox semesterBox = new BrutalComboBox();
        private readonly DataGridView grid;

        /// <summary>
        /// Builds the page for the given student.
        /// </summary>
        public AcademicRecordPage(StudentModel student)
        {
            enrollments = new EnrollmentRepository().GetByStudent(student.StudentId);

            searchBox = SearchBox("Search course code or name");
            List<ListOption> semesters = new List<ListOption> { new ListOption("All semesters", null) };
            semesters.AddRange(enrollments
                .Select(e => e.Semester)
                .GroupBy(s => s.Id)
                .Select(g => g.First())
                .OrderByDescending(s => s.StartDate)
                .Select(s => new ListOption(s.Name, s.Id)));
            semesterBox.SetOptions(semesters);

            ToolbarPanel toolbar = new ToolbarPanel();
            toolbar.AddLeft(searchBox, 420);
            toolbar.AddLeft(semesterBox, 280);
            AddToolbar(toolbar);

            grid = RecordGrid.Create();
            GridStyle.ShowWhenEmpty(grid, () => enrollments.Count == 0
                ? "You haven't taken any courses yet"
                : "No courses match your search");
            AddFill(Card(null, grid));

            searchBox.TextChanged += (sender, e) => Refill();
            semesterBox.SelectedIndexChanged += (sender, e) => Refill();
            Refill();
        }

        /// <summary>
        /// Refills the record grid using the current search and filter.
        /// </summary>
        private void Refill()
        {
            object semesterId = semesterBox.SelectedValue;
            string search = searchBox.Text;
            RecordGrid.Fill(grid, enrollments.Where(e =>
                (semesterId == null || Equals(e.Semester.Id, semesterId))
                && Matches(search, e.Course.Code, e.Course.Name)));
        }
    }
}
