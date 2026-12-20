using System.Collections.Generic;
using System.Windows.Forms;
using App.Helpers;
using App.Models;

namespace App.Forms.Common
{
    /// <summary>
    /// Creates and fills the grid used to show a student's academic record.
    /// </summary>
    public static class RecordGrid
    {
        /// <summary>
        /// Creates an empty academic record grid.
        /// </summary>
        public static DataGridView Create()
        {
            DataGridView grid = GridStyle.Create("Code", "Course", "Type", "Semester", "Grade", "Status");
            GridStyle.UseMonoFont(grid, 0, 4);
            GridStyle.UsePills(grid, 2, 5);
            grid.RowTemplate.Height = 46;
            grid.Columns[0].FillWeight = 55;
            grid.Columns[1].FillWeight = 170;
            grid.Columns[2].FillWeight = 55;
            grid.Columns[3].FillWeight = 70;
            grid.Columns[4].FillWeight = 40;
            grid.Columns[5].FillWeight = 80;
            return grid;
        }

        /// <summary>
        /// Fills the grid with enrollments, newest semester first.
        /// </summary>
        public static void Fill(DataGridView grid, IEnumerable<Enrollment> enrollments)
        {
            grid.SuspendLayout();
            grid.Rows.Clear();
            foreach (Enrollment enrollment in enrollments)
            {
                int index = grid.Rows.Add(
                    enrollment.Course.Code,
                    enrollment.Course.Name,
                    TypeText(enrollment.Course),
                    enrollment.Semester.Name,
                    string.IsNullOrEmpty(enrollment.Grade) ? "-" : enrollment.Grade,
                    StatusText(enrollment.Status));
                grid.Rows[index].Tag = enrollment;
            }
            grid.ResumeLayout();
        }

        /// <summary>
        /// Returns "Core" or the course's track for the type column.
        /// </summary>
        public static string TypeText(Course course)
        {
            return course == null || course.IsCore() ? "CORE" : "TRACK";
        }

        /// <summary>
        /// Returns the readable text for an enrollment status.
        /// </summary>
        public static string StatusText(EnrollmentStatus status)
        {
            switch (status)
            {
                case EnrollmentStatus.Completed:
                    return "COMPLETED";
                case EnrollmentStatus.InProgress:
                    return "IN-PROGRESS";
                case EnrollmentStatus.Failed:
                    return "FAILED";
                default:
                    return "PENDING";
            }
        }
    }
}
