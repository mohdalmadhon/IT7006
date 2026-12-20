using System;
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
    /// Student home page: progress figures, next semester's plan and recent results.
    /// </summary>
    public class StudentHomePage : DashboardPage
    {
        /// <summary>
        /// Builds the student home page. The stat cards and card buttons use navigate to open other pages.
        /// </summary>
        public StudentHomePage(StudentModel student, Action<int> navigate)
        {
            SemesterRepository semesterRepository = new SemesterRepository();
            List<Enrollment> enrollments = new EnrollmentRepository().GetByStudent(student.StudentId);
            List<Course> curriculum = new CourseRepository().GetCurriculum(student.SpecializationId);
            Specialization track = new SpecializationRepository().GetById(student.SpecializationId);
            Semester current = semesterRepository.GetCurrent();
            Semester next = semesterRepository.GetNext();

            HashSet<Guid> completed = new HashSet<Guid>(enrollments
                .Where(e => e.Status == EnrollmentStatus.Completed)
                .Select(e => e.Course.Id));
            HashSet<Guid> inProgress = new HashSet<Guid>(enrollments
                .Where(e => e.Status == EnrollmentStatus.InProgress)
                .Select(e => e.Course.Id));
            int pending = curriculum.Count(c => !completed.Contains(c.Id) && !inProgress.Contains(c.Id));
            int completedInCurriculum = curriculum.Count(c => completed.Contains(c.Id));
            int progress = curriculum.Count == 0 ? 0 : (int)Math.Round(completedInCurriculum * 100.0 / curriculum.Count);
            string trackName = track == null ? "No" : track.Name;

            AddStats(
                Stat("COMPLETED", completed.Count.ToString(), "courses passed", () => navigate(1)),
                Stat("IN PROGRESS", inProgress.Count.ToString(), current == null ? "this semester" : current.Name, () => navigate(2)),
                Stat("PENDING", pending.ToString(), "still to take", () => navigate(2)),
                Stat("TRACK PROGRESS", progress + "%", trackName + " specialization", () => navigate(2)));

            CardPanel planCard = (CardPanel)BuildPlanCard(student, next);
            planCard.SetAction("COURSE PLAN  →", () => navigate(4));
            CardPanel resultsCard = (CardPanel)BuildResultsCard(enrollments);
            resultsCard.SetAction("FULL RECORD  →", () => navigate(1));
            AddColumns(52f, planCard, resultsCard);
        }

        /// <summary>
        /// Builds the card describing the student's plan for next semester.
        /// </summary>
        private static Control BuildPlanCard(StudentModel student, Semester next)
        {
            CoursePlan plan = null;
            if (next != null)
            {
                plan = new CoursePlanRepository().GetByStudent(student.StudentId)
                    .FirstOrDefault(p => p.Semester != null && p.Semester.Id == next.Id);
            }

            Panel body = new Panel { BackColor = Theme.Surface };
            DataGridView courses = GridStyle.Create("Code", "Course");
            GridStyle.UseMonoFont(courses, 0);
            courses.Columns[0].FillWeight = 35;
            if (plan != null)
            {
                foreach (Course course in plan.Courses)
                {
                    courses.Rows.Add(course.Code, course.Name);
                }
            }

            AlertBox alert;
            if (next == null)
            {
                alert = Alert(AlertKind.Info, "No upcoming semester yet", "The administrator hasn't opened the next semester.");
            }
            else if (plan == null)
            {
                alert = Alert(AlertKind.Info, "No plan submitted yet",
                    "Choose your " + next.Name + " courses on the Course Plan page and send them to your adviser.");
            }
            else if (plan.Status == PlanStatus.Approved)
            {
                alert = Alert(AlertKind.Info, "Your plan was approved",
                    string.IsNullOrEmpty(plan.AdviserRemarks) ? "You can register these courses." : plan.AdviserRemarks);
            }
            else if (plan.Status == PlanStatus.Declined)
            {
                alert = Alert(AlertKind.Warning, "Your plan was declined",
                    string.IsNullOrEmpty(plan.AdviserRemarks) ? "Revise your plan and submit it again." : plan.AdviserRemarks);
            }
            else
            {
                alert = Alert(AlertKind.Info, "Your plan is with your adviser",
                    "Submitted " + plan.SubmittedAt.ToString("d MMM yyyy") + " with " + plan.Courses.Count + " courses.");
            }

            body.Controls.Add(courses);
            body.Controls.Add(Spacer(16));
            body.Controls.Add(alert);

            string title = next == null ? "Next semester" : "Next semester: " + next.Name;
            return Card(title, body);
        }

        /// <summary>
        /// Builds the card listing the student's most recent results.
        /// </summary>
        private static Control BuildResultsCard(List<Enrollment> enrollments)
        {
            DataGridView results = GridStyle.Create("Code", "Course", "Semester", "Grade", "Status");
            GridStyle.UseMonoFont(results, 0, 3);
            results.Columns[0].FillWeight = 60;
            results.Columns[2].FillWeight = 70;
            results.Columns[3].FillWeight = 40;
            results.Columns[4].FillWeight = 60;

            IEnumerable<Enrollment> recent = enrollments
                .Where(e => e.Status == EnrollmentStatus.Completed || e.Status == EnrollmentStatus.Failed)
                .OrderByDescending(e => e.Semester.StartDate)
                .ThenBy(e => e.Course.Code)
                .Take(8);

            foreach (Enrollment enrollment in recent)
            {
                results.Rows.Add(
                    enrollment.Course.Code,
                    enrollment.Course.Name,
                    enrollment.Semester.Name,
                    enrollment.Grade ?? "-",
                    enrollment.Status == EnrollmentStatus.Completed ? "Completed" : "Failed");
            }

            return Card("Recent results", results);
        }
    }
}
