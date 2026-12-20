using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using App.Data.Repositories;
using App.Forms.Common;
using App.Helpers;
using App.Models;
using App.Reports;
using App.Services;
using AdviserModel = App.Models.Adviser;
using StudentModel = App.Models.Student;

namespace App.Forms.Adviser
{
    /// <summary>
    /// Adviser reports page: course progression report and plan status report, with print and PDF export.
    /// </summary>
    public class ReportsPage : DashboardPage, IPageHeading
    {
        private readonly AdviserModel adviser;
        private readonly List<StudentModel> advisees;
        private readonly List<Enrollment> enrollments;
        private readonly List<Course> courses;
        private readonly List<CoursePlan> plans;
        private readonly List<Semester> semesters;
        private readonly Dictionary<Guid, string> tracks;
        private readonly Semester current;
        private readonly Semester next;
        private int view;
        private StudentModel student;
        private Semester planSemester;
        private ReportDocument document;

        /// <summary>
        /// Builds the reports page for the given adviser.
        /// </summary>
        public ReportsPage(AdviserModel adviser)
        {
            this.adviser = adviser;
            advisees = new UserRepository().GetStudentsByAdviser(adviser.AdviserId);
            HashSet<string> ids = new HashSet<string>(advisees.Select(a => a.StudentId));
            enrollments = new EnrollmentRepository().GetAll().Where(e => ids.Contains(e.StudentId)).ToList();
            courses = new CourseRepository().GetAll();
            plans = new CoursePlanRepository().GetByAdviser(adviser.AdviserId);
            SemesterRepository semesterRepository = new SemesterRepository();
            semesters = semesterRepository.GetAll();
            current = semesterRepository.GetCurrent();
            next = semesterRepository.GetNext();
            tracks = new SpecializationRepository().GetAll().ToDictionary(s => s.Id, s => s.Name);
            student = advisees.FirstOrDefault();
            Semester preferred = next ?? current;
            planSemester = (preferred == null ? null : semesters.FirstOrDefault(s => s.Id == preferred.Id)) ?? semesters.LastOrDefault();
            Build();
        }

        public string Heading { get; private set; }

        public string Subtitle { get; private set; }

        /// <summary>
        /// Rebuilds the page for the selected report type.
        /// </summary>
        private void Build()
        {
            ClearRows();
            ToggleGroup toggles = new ToggleGroup(new[] { "Progression", "Plan status" });
            toggles.Select(view);
            toggles.SelectionChanged += (sender, e) =>
            {
                view = toggles.SelectedIndex;
                BeginInvoke((Action)Build);
            };

            BrutalButton printButton = SecondaryButton("⎙  PRINT");
            printButton.Click += (sender, e) => BeginInvoke((Action)Print);
            BrutalButton exportButton = PrimaryButton("↓  EXPORT PDF");
            exportButton.Click += (sender, e) => BeginInvoke((Action)ExportPdf);

            ToolbarPanel toolbar = new ToolbarPanel();
            toolbar.AddLeft(toggles, 0);
            if (view == 0)
            {
                BrutalComboBox studentBox = new BrutalComboBox();
                studentBox.SetOptions(advisees.Select(s => new ListOption(s.GetFullName() + " (" + s.StudentId + ")", s)));
                if (student != null)
                {
                    studentBox.SelectValue(student);
                }
                studentBox.SelectedIndexChanged += (sender, e) =>
                {
                    StudentModel chosen = studentBox.SelectedValue as StudentModel;
                    if (chosen != null && chosen != student)
                    {
                        student = chosen;
                        BeginInvoke((Action)Build);
                    }
                };
                toolbar.AddLeft(studentBox, 360);
            }
            else
            {
                BrutalComboBox semesterBox = new BrutalComboBox();
                semesterBox.SetOptions(semesters.OrderByDescending(s => s.StartDate).Select(s => new ListOption(s.Name, s)));
                if (planSemester != null)
                {
                    semesterBox.SelectValue(planSemester);
                }
                semesterBox.SelectedIndexChanged += (sender, e) =>
                {
                    Semester chosen = semesterBox.SelectedValue as Semester;
                    if (chosen != null && chosen != planSemester)
                    {
                        planSemester = chosen;
                        BeginInvoke((Action)Build);
                    }
                };
                toolbar.AddLeft(semesterBox, 240);
            }
            toolbar.AddRight(exportButton, 0);
            toolbar.AddRight(printButton, 0);
            AddToolbar(toolbar);

            if (view == 0)
            {
                BuildProgression();
            }
            else
            {
                BuildPlanStatus();
            }
            RefreshHeading();
        }

        /// <summary>
        /// Builds the course progression report: GPA, completed courses and an expected path to graduation.
        /// </summary>
        private void BuildProgression()
        {
            Heading = "Progression Report";
            Subtitle = "Course progression of one advisee against the curriculum";
            if (student == null)
            {
                ShowEmpty("No advisees yet", "Reports appear once the administrator assigns students to you.");
                return;
            }

            int startYear;
            int startNumber;
            StartSemester(out startYear, out startNumber);
            List<Enrollment> history = enrollments.Where(e => e.StudentId == student.StudentId).ToList();
            ProgressionReport report = ProgressionReport.Build(student.SpecializationId, courses, history, startYear, startNumber);
            string track = TrackName(student);
            string gpa = report.Gpa.HasValue ? report.Gpa.Value.ToString("0.00", CultureInfo.InvariantCulture) : "—";

            AddStats(
                Stat("OVERALL", report.Percent + "%", report.CompletedCount + " of " + report.CurriculumCount + " courses"),
                Stat("GPA", gpa, report.Gpa.HasValue ? "cumulative" : "no grades yet"),
                Stat("EXPECTED GRADUATION", report.ExpectedGraduation, report.GraduationNote));

            RequirementBars bars = new RequirementBars { Dock = DockStyle.Top };
            bars.AddBar("Core courses", report.CoreDone, report.CoreTotal, Theme.Accent);
            bars.AddBar(track + " track", report.TrackDone, report.TrackTotal, Theme.Purple);
            Panel barsBody = new Panel { BackColor = Theme.Surface };
            barsBody.Controls.Add(bars);

            DataGridView remaining = GridStyle.Create("Code", "Course", "Earliest");
            remaining.RowTemplate.Height = 44;
            GridStyle.UseMonoFont(remaining, 0);
            remaining.Columns[0].FillWeight = 55;
            remaining.Columns[1].FillWeight = 150;
            remaining.Columns[2].FillWeight = 80;
            GridStyle.ShowWhenEmpty(remaining, () => "Nothing left to take");
            foreach (RemainingCourse course in report.Remaining)
            {
                remaining.Rows.Add(course.Course.Code, course.Course.Name, course.Earliest);
            }

            AddColumns(45f, Card("Progress by requirement", barsBody), Card("Remaining courses", remaining));

            document = new ReportDocument("Progression Report",
                student.GetFullName() + " (" + student.StudentId + ") · " + track + " track · adviser " + adviser.GetFullName());
            document.AddFact("Overall", report.Percent + "% (" + report.CompletedCount + " of " + report.CurriculumCount + ")");
            document.AddFact("GPA", gpa);
            document.AddFact("Expected graduation", report.ExpectedGraduation);
            document.AddFact("In progress", report.InProgressCount + " courses");
            ReportTable requirements = document.AddTable("Progress by requirement", "Requirement", "Completed", "Total");
            requirements.AddRow("Core courses", report.CoreDone, report.CoreTotal);
            requirements.AddRow(track + " track", report.TrackDone, report.TrackTotal);
            ReportTable remainingTable = document.AddTable("Remaining courses", "Code", "Course", "Earliest");
            foreach (RemainingCourse course in report.Remaining)
            {
                remainingTable.AddRow(course.Course.Code, course.Course.Name, course.Earliest);
            }
            ReportTable historyTable = document.AddTable("Academic history", "Code", "Course", "Semester", "Grade", "Status");
            foreach (Enrollment enrollment in history.OrderBy(e => e.Semester.StartDate).ThenBy(e => e.Course.Code))
            {
                historyTable.AddRow(enrollment.Course.Code, enrollment.Course.Name, enrollment.Semester.Name,
                    enrollment.Grade ?? "-", RecordGrid.StatusText(enrollment.Status));
            }
        }

        /// <summary>
        /// Builds the plan status report: which advisees submitted plans and what was decided.
        /// </summary>
        private void BuildPlanStatus()
        {
            Heading = "Advisee Plan Status Report";
            Subtitle = (planSemester == null ? "No semesters yet" : planSemester.Name) + " · all advisees of " + adviser.GetFullName();
            if (planSemester == null)
            {
                ShowEmpty("No semesters yet", "The administrator hasn't created any semesters.");
                return;
            }

            PlanStatusReport report = PlanStatusReport.Build(planSemester, advisees, plans, enrollments, courses, tracks);
            AddStats(
                Stat("SUBMITTED", report.SubmittedCount.ToString(), "of " + report.AdviseeCount + " advisees"),
                Stat("APPROVED", report.ApprovedCount.ToString(), report.PendingCount + " waiting for review"),
                Stat("DECLINED", report.DeclinedCount.ToString(), "need a revised plan"),
                Stat("MISSING", report.MissingCount.ToString(), "no plan yet"));

            DataGridView grid = GridStyle.Create("Student", "Track", "Courses", "Submitted", "Status", "Blocked courses");
            grid.RowTemplate.Height = 48;
            GridStyle.UsePills(grid, 4);
            grid.Columns[0].FillWeight = 130;
            grid.Columns[2].FillWeight = 60;
            grid.Columns[4].FillWeight = 100;
            GridStyle.ShowWhenEmpty(grid, () => "No students are assigned to you yet");
            foreach (PlanStatusRow row in report.Rows)
            {
                grid.Rows.Add(row.Student.GetFullName(), row.Track,
                    row.Plan == null ? "—" : row.Plan.Courses.Count.ToString(),
                    row.Plan == null ? "—" : row.Plan.SubmittedAt.ToString("d MMM"),
                    row.StatusText,
                    row.Plan == null || row.Plan.Status != null ? "—" : row.BlockedCourses.ToString());
            }
            AddFill(Card(null, grid));

            document = new ReportDocument("Advisee Plan Status Report",
                planSemester.Name + " · all advisees of " + adviser.GetFullName());
            document.AddFact("Submitted", report.SubmittedCount + " of " + report.AdviseeCount);
            document.AddFact("Approved", report.ApprovedCount.ToString());
            document.AddFact("Declined", report.DeclinedCount.ToString());
            document.AddFact("Missing", report.MissingCount.ToString());
            ReportTable table = document.AddTable("Advisees", "Student", "ID", "Track", "Courses", "Submitted", "Status", "Blocked");
            foreach (PlanStatusRow row in report.Rows)
            {
                table.AddRow(row.Student.GetFullName(), row.Student.StudentId, row.Track,
                    row.Plan == null ? "—" : row.Plan.Courses.Count.ToString(),
                    row.Plan == null ? "—" : row.Plan.SubmittedAt.ToString("d MMM yyyy"),
                    row.StatusText,
                    row.Plan == null || row.Plan.Status != null ? "—" : row.BlockedCourses.ToString());
            }
        }

        /// <summary>
        /// Shows a message instead of a report when there is nothing to report.
        /// </summary>
        private void ShowEmpty(string title, string details)
        {
            document = null;
            Panel empty = new Panel { BackColor = Theme.Surface };
            empty.Controls.Add(Alert(AlertKind.Info, title, details));
            AddFill(Card(null, empty));
        }

        /// <summary>
        /// Finds the semester the progression report should start from.
        /// </summary>
        private void StartSemester(out int year, out int number)
        {
            if (next != null)
            {
                year = next.Year;
                number = next.SemesterNumber;
            }
            else if (current != null)
            {
                year = current.SemesterNumber == 2 ? current.Year + 1 : current.Year;
                number = current.SemesterNumber == 2 ? 1 : 2;
            }
            else
            {
                year = DateTime.Today.Year;
                number = DateTime.Today.Month <= 6 ? 2 : 1;
                if (number == 1)
                {
                    year++;
                }
            }
        }

        /// <summary>
        /// Returns the name of a student's specialization.
        /// </summary>
        private string TrackName(StudentModel s)
        {
            string name;
            return tracks.TryGetValue(s.SpecializationId, out name) ? name : "Core";
        }

        /// <summary>
        /// Prints the report currently shown.
        /// </summary>
        private void Print()
        {
            if (document == null)
            {
                return;
            }
            try
            {
                using (ReportPrinter printer = new ReportPrinter(document))
                {
                    printer.ShowPrintDialog(FindForm());
                }
            }
            catch (Exception ex) when (ex is System.Drawing.Printing.InvalidPrinterException || ex is InvalidOperationException || ex is System.ComponentModel.Win32Exception)
            {
                ErrorLogger.Log(ex, "Print report");
                MessageBox.Show(FindForm(), "Couldn't print the report: " + ex.Message, "SCAIS - Print",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// Asks for a file name and saves the report currently shown as a PDF.
        /// </summary>
        private void ExportPdf()
        {
            if (document == null)
            {
                return;
            }
            if (!ReportPrinter.PdfPrinterInstalled)
            {
                MessageBox.Show(FindForm(),
                    "Export PDF uses Windows' built-in \"" + ReportPrinter.PdfPrinterName + "\" printer, which isn't installed on this computer. Use Print and choose another PDF printer instead.",
                    "SCAIS - Export PDF", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string name = (document.Title + " " + (view == 0 && student != null ? student.StudentId : planSemester == null ? string.Empty : planSemester.Name)).Trim();
            using (SaveFileDialog dialog = new SaveFileDialog
            {
                Filter = "PDF file (*.pdf)|*.pdf",
                FileName = name + ".pdf",
                Title = "Export report as PDF"
            })
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    using (ReportPrinter printer = new ReportPrinter(document))
                    {
                        printer.ExportPdf(dialog.FileName);
                    }
                    MessageDialog.Show(FindForm(), "Report exported", "Saved to " + dialog.FileName, "OK", AlertKind.Success);
                }
                catch (Exception ex) when (ex is System.IO.IOException || ex is UnauthorizedAccessException
                    || ex is System.Drawing.Printing.InvalidPrinterException || ex is InvalidOperationException
                    || ex is System.ComponentModel.Win32Exception)
                {
                    ErrorLogger.Log(ex, "Export report");
                    MessageBox.Show(FindForm(), "Couldn't export the PDF: " + ex.Message, "SCAIS - Export PDF",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}
