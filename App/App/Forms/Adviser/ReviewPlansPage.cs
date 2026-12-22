using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using App.Data.Repositories;
using App.Helpers;
using App.Models;
using App.Services;
using AdviserModel = App.Models.Adviser;
using StudentModel = App.Models.Student;

namespace App.Forms.Adviser
{
    /// <summary>
    /// Task 13: lists the advisees' course plans (pending, approved, declined), shows one plan
    /// with the requisite check for each course, and lets the adviser approve, modify or
    /// decline a pending plan. Every decision reloads the complete plan from the database first
    /// and is refused if the plan was deleted, already decided or resubmitted in the meantime.
    /// </summary>
    public class ReviewPlansPage : UserControl
    {
        private const int PendingTab = 0;
        private const int ApprovedTab = 1;
        private const int DeclinedTab = 2;

        private enum Decision
        {
            Approve,
            Modify,
            Decline
        }

        private readonly AdviserModel adviser;
        private readonly CoursePlanRepository planRepository = new CoursePlanRepository();
        private Dictionary<string, StudentModel> advisees = new Dictionary<string, StudentModel>(StringComparer.OrdinalIgnoreCase);
        private List<AdviserCourse> courses = new List<AdviserCourse>();
        private Dictionary<Guid, AdviserCourse> courseById = new Dictionary<Guid, AdviserCourse>();
        private Dictionary<Guid, AdviserSemester> semesterById = new Dictionary<Guid, AdviserSemester>();
        private Dictionary<Guid, HashSet<Guid>> offerings = new Dictionary<Guid, HashSet<Guid>>();
        private ILookup<string, AdviseeRecordEntry> records;
        private List<CoursePlan> plans = new List<CoursePlan>();
        private int tab = PendingTab;
        private AlertKind noticeKind;
        private string noticeTitle;
        private string noticeDetails;

        public ReviewPlansPage(AdviserModel adviser)
        {
            if (adviser == null)
            {
                throw new ArgumentNullException(nameof(adviser));
            }
            this.adviser = adviser;
            BackColor = Theme.Background;
            LoadData();
            ShowList();
        }

        /// <summary>
        /// Loads the advisees, the catalog, semesters, offerings, records and the advisees' plans.
        /// </summary>
        private void LoadData()
        {
            AdviserDataRepository data = new AdviserDataRepository();
            List<StudentModel> students = data.GetAdvisees(adviser.AdviserId);
            Dictionary<string, StudentModel> byId = new Dictionary<string, StudentModel>(StringComparer.OrdinalIgnoreCase);
            foreach (StudentModel student in students.Where(s => !string.IsNullOrWhiteSpace(s.StudentId)))
            {
                byId[student.StudentId.Trim()] = student;
            }
            List<AdviserCourse> catalog = data.GetCourses();
            Dictionary<Guid, AdviserSemester> semesters = data.GetSemesters().ToDictionary(s => s.Id);
            Dictionary<Guid, HashSet<Guid>> offered = data.GetOfferings();
            ILookup<string, AdviseeRecordEntry> studentRecords = data.GetRecordsForAdviser(adviser.AdviserId)
                .ToLookup(r => r.StudentId.Trim(), StringComparer.OrdinalIgnoreCase);
            List<CoursePlan> loadedPlans = data.GetPlansFor(students);

            // Replace the fields only after everything loaded, so a failed reload keeps the previous data.
            advisees = byId;
            courses = catalog;
            courseById = catalog.ToDictionary(c => c.Id);
            semesterById = semesters;
            offerings = offered;
            records = studentRecords;
            plans = loadedPlans;
        }

        /// <summary>
        /// Reloads after a decision. If the reload fails, the previous data stays on screen.
        /// </summary>
        private void Reload()
        {
            try
            {
                LoadData();
            }
            catch (Exception ex) when (AdviserUi.IsDataError(ex))
            {
                AdviserUi.ShowDataError(FindForm(), "reload the plans", ex);
            }
        }

        // ---------------------------------------------------------------- list

        /// <summary>
        /// Shows the plans of the selected tab.
        /// </summary>
        private void ShowList()
        {
            ClearPage();

            List<CoursePlan> pending = plans.Where(p => p.Status == null).OrderBy(p => p.SubmittedAt).ToList();
            List<CoursePlan> approved = plans.Where(p => p.Status == PlanStatus.Approved).OrderByDescending(p => p.SubmittedAt).ToList();
            List<CoursePlan> declined = plans.Where(p => p.Status == PlanStatus.Declined).OrderByDescending(p => p.SubmittedAt).ToList();
            List<CoursePlan> shown = tab == ApprovedTab ? approved : tab == DeclinedTab ? declined : pending;

            FlowLayoutPanel tabs = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 64,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Theme.Background
            };
            tabs.Controls.Add(TabButton("PENDING (" + pending.Count + ")", PendingTab));
            tabs.Controls.Add(TabButton("APPROVED (" + approved.Count + ")", ApprovedTab));
            tabs.Controls.Add(TabButton("DECLINED (" + declined.Count + ")", DeclinedTab));

            Panel body = AdviserUi.Surface();
            Control list;
            if (shown.Count == 0)
            {
                Panel empty = AdviserUi.Surface();
                empty.Controls.Add(AdviserUi.Alert(AlertKind.Info,
                    tab == PendingTab ? "No plans are waiting for review" : tab == ApprovedTab ? "No approved plans" : "No declined plans",
                    tab == PendingTab ? "Plans your advisees submit appear here." : "Plans appear here after you decide on them."));
                list = empty;
            }
            else
            {
                DataGridView grid = AdviserUi.CreateGrid("Student", "Student ID", "Semester", "Courses", "Submitted", "Requisites", "Status");
                foreach (CoursePlan plan in shown)
                {
                    StudentModel student = StudentOf(plan);
                    string requisites = "-";
                    if (plan.Status == null)
                    {
                        int unmet = CheckPlan(plan, plan.CourseIds).Count(c => !c.IsEligible);
                        requisites = unmet == 0 ? "All met" : unmet + (unmet == 1 ? " course not met" : " courses not met");
                    }
                    int index = grid.Rows.Add(
                        student == null ? plan.StudentId : student.GetFullName(),
                        plan.StudentId,
                        SemesterName(plan.SemesterId),
                        plan.CourseIds.Count,
                        plan.SubmittedAt.ToString("d MMM yyyy, HH:mm"),
                        requisites,
                        AdviserUi.PlanStatusText(plan));
                    grid.Rows[index].Tag = plan.Id;
                }
                grid.CellDoubleClick += (sender, e) =>
                {
                    if (e.RowIndex >= 0 && grid.Rows[e.RowIndex].Tag is Guid)
                    {
                        Guid id = (Guid)grid.Rows[e.RowIndex].Tag;
                        BeginInvoke((Action)(() => ShowPlan(id)));
                    }
                };

                BrutalButton review = AdviserUi.PrimaryButton(tab == PendingTab ? "REVIEW PLAN" : "VIEW PLAN", 190);
                review.Click += (sender, e) =>
                {
                    if (grid.CurrentRow != null && grid.CurrentRow.Tag is Guid)
                    {
                        Guid id = (Guid)grid.CurrentRow.Tag;
                        BeginInvoke((Action)(() => ShowPlan(id)));
                    }
                };
                Panel buttons = new Panel { Dock = DockStyle.Top, Height = 62, BackColor = Theme.Surface };
                review.Location = new Point(0, 4);
                buttons.Controls.Add(review);

                Panel listBody = AdviserUi.Surface();
                // Docked controls are laid out in reverse order of adding: fill first, then the button row.
                listBody.Controls.Add(grid);
                listBody.Controls.Add(buttons);
                list = listBody;
            }
            body.Controls.Add(list);

            BrutalPanel card = AdviserUi.Card(
                tab == PendingTab ? "Plans waiting for review" : tab == ApprovedTab ? "Approved plans" : "Declined plans", body);

            // Docked controls are laid out in reverse order of adding: fill first, then the top rows from the bottom up.
            Controls.Add(card);
            AddNoticeIfAny();
            Controls.Add(tabs);
        }

        private BrutalButton TabButton(string text, int index)
        {
            BrutalButton button = index == tab ? AdviserUi.PrimaryButton(text, 190) : AdviserUi.SecondaryButton(text, 190);
            button.BackColor = Theme.Background;
            button.Margin = new Padding(0, 0, 12, 0);
            button.Click += (sender, e) =>
            {
                tab = index;
                BeginInvoke((Action)ShowList);
            };
            return button;
        }

        // ---------------------------------------------------------------- one plan

        /// <summary>
        /// Shows one plan: its courses with the requisite check, the decision (if any) and the actions.
        /// </summary>
        private void ShowPlan(Guid planId)
        {
            CoursePlan plan = plans.FirstOrDefault(p => p.Id == planId);
            if (plan == null)
            {
                SetNotice(AlertKind.Warning, "Plan not found", "The plan may have been deleted. The list has been refreshed.");
                Reload();
                ShowList();
                return;
            }

            ClearPage();
            StudentModel student = StudentOf(plan);
            string studentName = student == null ? plan.StudentId : student.GetFullName();
            List<AdviserCourseCheck> checks = CheckPlan(plan, plan.CourseIds);

            BrutalButton back = AdviserUi.SecondaryButton("BACK TO PLANS", 210);
            back.BackColor = Theme.Background;
            back.Click += (sender, e) => BeginInvoke((Action)ShowList);
            Panel toolbar = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Theme.Background };
            back.Location = new Point(0, 0);
            toolbar.Controls.Add(back);

            // Left: requested courses with their requisite checks.
            DataGridView grid = AdviserUi.CreateGrid("Code", "Course", "Type", "Requisites");
            foreach (AdviserCourseCheck check in checks)
            {
                grid.Rows.Add(check.Course.Code, check.Course.Name, check.Course.IsCommon ? "Common" : "Track",
                    AdviserEligibility.Describe(check));
            }
            foreach (Guid missing in plan.CourseIds.Where(id => !courseById.ContainsKey(id)))
            {
                grid.Rows.Add("?", "(course not in the catalog: " + missing + ")", "-", "-");
            }

            Panel left = AdviserUi.Surface();
            left.Controls.Add(grid);
            if (plan.Status == null)
            {
                Panel buttons = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Theme.Surface };
                BrutalButton approve = new BrutalButton { Text = "APPROVE", Width = 160, Height = 48, FillColor = Theme.Success, TextColor = Color.White, Location = new Point(0, 4) };
                BrutalButton modify = AdviserUi.SecondaryButton("MODIFY", 160);
                modify.Location = new Point(176, 4);
                BrutalButton decline = AdviserUi.DangerButton("DECLINE", 160);
                decline.Location = new Point(352, 4);
                approve.Click += (sender, e) => BeginInvoke((Action)(() => Decide(plan, Decision.Approve)));
                modify.Click += (sender, e) => BeginInvoke((Action)(() => Decide(plan, Decision.Modify)));
                decline.Click += (sender, e) => BeginInvoke((Action)(() => Decide(plan, Decision.Decline)));
                buttons.Controls.Add(approve);
                buttons.Controls.Add(modify);
                buttons.Controls.Add(decline);
                // Docked controls are laid out in reverse order of adding: these go above the grid, bottom up.
                left.Controls.Add(buttons);
                int unmet = checks.Count(c => !c.IsEligible);
                if (unmet > 0)
                {
                    left.Controls.Add(AdviserUi.Spacer(10));
                    left.Controls.Add(AdviserUi.Alert(AlertKind.Warning,
                        unmet + (unmet == 1 ? " course doesn't" : " courses don't") + " meet the requisites",
                        "Look at the Requisites column before approving, or modify or decline the plan."));
                }
            }
            else
            {
                bool approved = plan.Status == PlanStatus.Approved;
                left.Controls.Add(AdviserUi.Spacer(10));
                left.Controls.Add(AdviserUi.Alert(approved ? AlertKind.Info : AlertKind.Warning,
                    approved ? "This plan was approved" : "This plan was declined",
                    "Remarks to the student: " + (string.IsNullOrWhiteSpace(plan.AdviserRemarks) ? "none" : plan.AdviserRemarks)));
            }

            BrutalPanel card = AdviserUi.Card("Plan of " + studentName + " (" + plan.StudentId + ") for "
                + SemesterName(plan.SemesterId) + " · " + plan.CourseIds.Count + " courses", left);

            // Docked controls are laid out in reverse order of adding: fill first, then the toolbar.
            Controls.Add(card);
            Controls.Add(toolbar);
        }

        // ---------------------------------------------------------------- decisions

        /// <summary>
        /// Approves, modifies or declines a pending plan. The complete plan is reloaded from the
        /// database before the dialog opens and again before saving, and the decision is refused
        /// if the plan changed in the meantime.
        /// </summary>
        private void Decide(CoursePlan shown, Decision decision)
        {
            CoursePlan current = LoadUnchanged(shown);
            if (current == null)
            {
                return;
            }

            StudentModel student = StudentOf(current);
            string studentName = student == null ? current.StudentId : student.GetFullName();
            string semesterName = SemesterName(current.SemesterId);
            int resultTab;
            string doneTitle;

            if (decision == Decision.Approve)
            {
                int unmet = CheckPlan(current, current.CourseIds).Count(c => !c.IsEligible);
                string remarks;
                using (ApprovePlanDialog dialog = new ApprovePlanDialog(studentName, semesterName, current.CourseIds.Count, unmet))
                {
                    if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
                    {
                        return;
                    }
                    remarks = dialog.Remarks;
                }
                CoursePlan latest = LoadUnchanged(current);
                if (latest == null)
                {
                    return;
                }
                latest.AdviserRemarks = remarks;
                latest.Approve();
                if (!Save(latest, false))
                {
                    return;
                }
                resultTab = ApprovedTab;
                doneTitle = "Plan approved";
            }
            else if (decision == Decision.Decline)
            {
                string remarks;
                using (DeclinePlanDialog dialog = new DeclinePlanDialog(studentName, semesterName))
                {
                    if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
                    {
                        return;
                    }
                    remarks = dialog.Remarks;
                }
                CoursePlan latest = LoadUnchanged(current);
                if (latest == null)
                {
                    return;
                }
                latest.AdviserRemarks = remarks;
                latest.Decline();
                if (!Save(latest, false))
                {
                    return;
                }
                resultTab = DeclinedTab;
                doneTitle = "Plan declined";
            }
            else
            {
                if (student == null)
                {
                    SetNotice(AlertKind.Warning, "Can't modify this plan",
                        "The student is no longer assigned to you. The list has been refreshed.");
                    Reload();
                    ShowList();
                    return;
                }
                List<AdviseeRecordEntry> record = RecordOf(current.StudentId);
                AdviserEligibility eligibility = new AdviserEligibility(courses, record);
                HashSet<Guid> offered;
                if (!offerings.TryGetValue(current.SemesterId, out offered))
                {
                    offered = new HashSet<Guid>();
                }
                // The plan's own courses plus the other offered courses the student could choose.
                List<AdviserCourse> choices = current.CourseIds
                    .Where(id => courseById.ContainsKey(id))
                    .Select(id => courseById[id])
                    .Concat(eligibility.Choices(offered, student.SpecializationId))
                    .GroupBy(c => c.Id)
                    .Select(g => g.First())
                    .OrderBy(c => c.Code, StringComparer.OrdinalIgnoreCase)
                    .ToList();

                List<Guid> selected;
                string reason;
                using (ModifyPlanDialog dialog = new ModifyPlanDialog(studentName, semesterName, choices, current.CourseIds, eligibility))
                {
                    if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
                    {
                        return;
                    }
                    selected = dialog.SelectedCourseIds;
                    reason = dialog.Reason;
                }
                CoursePlan latest = LoadUnchanged(current);
                if (latest == null)
                {
                    return;
                }
                HashSet<Guid> wanted = new HashSet<Guid>(selected);
                foreach (Guid removed in latest.CourseIds.Where(courseId => !wanted.Contains(courseId)).ToList())
                {
                    latest.RemoveCourse(removed);
                }
                foreach (Guid added in selected)
                {
                    latest.AddCourse(added);
                }
                latest.AdviserRemarks = reason;
                latest.Approve();
                if (!Save(latest, true))
                {
                    return;
                }
                resultTab = ApprovedTab;
                doneTitle = "Plan changed and approved";
            }

            SetNotice(AlertKind.Info, doneTitle, studentName + " will see your decision and remarks for " + semesterName + ".");
            tab = resultTab;
            Reload();
            ShowList();
        }

        /// <summary>
        /// Loads the complete plan (with its courses) from the database and checks that it is still
        /// the same pending submission as <paramref name="expected"/>. Returns it, or null after
        /// telling the adviser why the decision can't be made and refreshing the list.
        /// </summary>
        private CoursePlan LoadUnchanged(CoursePlan expected)
        {
            CoursePlan latest;
            try
            {
                latest = planRepository.GetById(expected.Id);
            }
            catch (Exception ex) when (AdviserUi.IsDataError(ex))
            {
                AdviserUi.ShowDataError(FindForm(), "load the plan", ex);
                return null;
            }

            string problem = null;
            if (latest == null)
            {
                problem = "This plan no longer exists. It may have been deleted.";
            }
            else if (latest.Status != null)
            {
                problem = "This plan has already been " + (latest.Status == PlanStatus.Approved ? "approved" : "declined") + ".";
            }
            else if (latest.SubmittedAt != expected.SubmittedAt
                || !new HashSet<Guid>(latest.CourseIds).SetEquals(expected.CourseIds))
            {
                problem = "The student changed this plan after it was loaded. Review the new version.";
            }
            if (problem == null)
            {
                return latest;
            }

            SetNotice(AlertKind.Warning, "Your decision wasn't saved", problem + " The list has been refreshed.");
            Reload();
            ShowList();
            return null;
        }

        /// <summary>
        /// Saves the decision (and the course list for a modified plan). Returns false if saving failed.
        /// </summary>
        private bool Save(CoursePlan plan, bool withCourses)
        {
            try
            {
                if (withCourses)
                {
                    planRepository.UpdateWithCourses(plan);
                }
                else
                {
                    planRepository.Update(plan);
                }
                return true;
            }
            catch (Exception ex) when (AdviserUi.IsDataError(ex) || ex is ArgumentException)
            {
                AdviserUi.ShowDataError(FindForm(), "save your decision", ex);
                Reload();
                ShowList();
                return false;
            }
        }

        // ---------------------------------------------------------------- helpers

        /// <summary>
        /// Checks every course of a plan, with the plan's other courses counting for corequisites.
        /// Courses missing from the catalog are skipped (they are listed separately).
        /// </summary>
        private List<AdviserCourseCheck> CheckPlan(CoursePlan plan, IEnumerable<Guid> courseIds)
        {
            List<Guid> ids = courseIds.ToList();
            AdviserEligibility eligibility = new AdviserEligibility(courses, RecordOf(plan.StudentId));
            HashSet<Guid> selection = new HashSet<Guid>(ids);
            return ids
                .Where(id => courseById.ContainsKey(id))
                .Select(id => eligibility.Check(courseById[id], selection))
                .ToList();
        }

        private StudentModel StudentOf(CoursePlan plan)
        {
            StudentModel student;
            return plan.StudentId != null && advisees.TryGetValue(plan.StudentId.Trim(), out student) ? student : null;
        }

        private List<AdviseeRecordEntry> RecordOf(string studentId)
        {
            return records == null
                ? new List<AdviseeRecordEntry>()
                : records[(studentId ?? string.Empty).Trim()].ToList();
        }

        private string SemesterName(Guid semesterId)
        {
            AdviserSemester semester;
            return semesterById.TryGetValue(semesterId, out semester) ? semester.Name : "-";
        }

        private void SetNotice(AlertKind kind, string title, string details)
        {
            noticeKind = kind;
            noticeTitle = title;
            noticeDetails = details;
        }

        /// <summary>
        /// Shows the pending notice (once) above the list.
        /// </summary>
        private void AddNoticeIfAny()
        {
            if (noticeTitle == null)
            {
                return;
            }
            Panel holder = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Theme.Background, Padding = new Padding(0, 0, 20, 14) };
            AlertBox alert = AdviserUi.Alert(noticeKind, noticeTitle, noticeDetails);
            alert.BackColor = Theme.Background;
            holder.Controls.Add(alert);
            Controls.Add(holder);
            noticeTitle = null;
            noticeDetails = null;
        }

        /// <summary>
        /// Removes and disposes the current view.
        /// </summary>
        private void ClearPage()
        {
            List<Control> old = Controls.Cast<Control>().ToList();
            Controls.Clear();
            foreach (Control control in old)
            {
                control.Dispose();
            }
        }
    }
}
