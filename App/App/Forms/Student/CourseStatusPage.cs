using System.Collections.Generic;
using System.Linq;
using App.Data.Repositories;
using App.Forms.Common;
using App.Helpers;
using App.Models;
using App.Services;
using StudentModel = App.Models.Student;

namespace App.Forms.Student
{
    /// <summary>
    /// Shows the student's courses in three columns: completed, in progress and pending.
    /// </summary>
    public class CourseStatusPage : DashboardPage, IPageHeading
    {
        /// <summary>
        /// Builds the page for the given student.
        /// </summary>
        public CourseStatusPage(StudentModel student)
        {
            List<Enrollment> enrollments = new EnrollmentRepository().GetByStudent(student.StudentId);
            List<Course> curriculum = new CourseRepository().GetCurriculum(student.SpecializationId);
            Specialization track = new SpecializationRepository().GetById(student.SpecializationId);
            StudentProgress progress = StudentProgress.Calculate(curriculum, enrollments);

            string trackName = track == null ? "Core" : track.Name;
            Subtitle = trackName + " track curriculum · " + progress.CurriculumCount + " courses";

            ProgressCard summary = new ProgressCard
            {
                Caption = "Curriculum progress",
                Summary = progress.CompletedCount + " / " + progress.CurriculumCount + " completed",
                Percent = progress.Percent,
                BackColor = Theme.Background
            };
            AddFixed(summary, 100f, 22);

            AddEqualColumns(
                Column("Completed", progress.Completed, "COMPLETED", "No completed courses yet"),
                Column("In progress", progress.InProgress, "IN-PROGRESS", "Nothing in progress this semester"),
                Column("Pending", progress.Pending, "PENDING", "Every course is done or underway"));
        }

        public string Heading
        {
            get { return null; }
        }

        public string Subtitle { get; }

        /// <summary>
        /// Builds one status column with a list of courses.
        /// </summary>
        private static CardPanel Column(string title, List<CourseProgressItem> items, string status, string emptyText)
        {
            CourseList list = new CourseList { EmptyText = emptyText };
            list.SetItems(items.Select(i => new CourseListItem(
                i.Course.Code,
                i.IsRetake ? i.Course.Name + " (retake)" : i.Course.Name,
                status)));

            CardPanel card = Card(title, list);
            card.Badge = items.Count.ToString();
            return card;
        }
    }
}
