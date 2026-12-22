using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using App.Data.Repositories;
using App.Helpers;
using App.Models;
using App.Reports;
using App.Services;
using AdviserModel = App.Models.Adviser;
using StudentModel = App.Models.Student;

namespace App.Forms.Adviser
{
    /// <summary>
    /// Review Plans (screen 13): the advisees' plans by status, one plan with the requisite check
    /// for each course, and the approve, modify and decline actions for a pending plan.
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
        private Dictionary<string, StudentModel> advisees;
        private List<AdviserCourse> courses;
        private Dictionary<Guid, AdviserCourse> courseById;
        private Dictionary<Guid, AdviserSemester> semesterById;
        private Dictionary<Guid, HashSet<Guid>> offerings;
        private ILookup<string, AdviseeRecordEntry> records;
        private List<CoursePlan> plans;
        private int tab = PendingTab;
        private AlertKind noticeKind;
        private string noticeTitle;
        private string noticeDetails;

        public ReviewPlansPage(AdviserModel adviser)
        {
            this.adviser = adviser;
            BackColor = Theme.Background;
            LoadData();
            ShowList();
        }

        private void LoadData()
        {
            AdviserDataRepository data = new AdviserDataRepository();
            Dictionary<string, StudentModel> students = data.GetAdvisees(adviser.AdviserId)
                .Where(s => !string.IsNullOrWhiteSpace(s.StudentId))
                .ToDictionary(s => s.StudentId.Trim(), StringComparer.OrdinalIgnoreCase);
            List<AdviserCourse> catalog = data.GetCourses();
            Dictionary<Guid, AdviserSemester> semesters = data.GetSemesters().ToDictionary(s => s.Id);
            Dictionary<Guid, HashSet<Guid>> offered = data.GetOfferings();
            ILookup<string, AdviseeRecordEntry> studentRecords = data.GetRecordsByStudent(adviser.AdviserId);
            List<CoursePlan> adviserPlans = planRepository.GetByAdviser(adviser.AdviserId);

            // the fields are only replaced once everything has loaded, so a failed reload keeps the old data
            advisees = students;
            courses = catalog;
            courseById = catalog.ToDictionary(c => c.Id);
            semesterById = semesters;
            offerings = offered;
            records = studentRecords;
            plans = adviserPlans;
        }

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

        private void ShowList()
        {
            AdviserUi.ClearControls(this);

            List<CoursePlan> pending = plans.Where(p => p.Status == null).OrderBy(p => p.SubmittedAt).ToList();
            List<CoursePlan> approved = plans.Where(p => p.Status == PlanStatus.Approved).OrderByDescending(p => p.SubmittedAt).ToList();
            List<CoursePlan> declined = plans.Where(p => p.Status == PlanStatus.Declined).OrderByDescending(p => p.SubmittedAt).ToList();
            List<CoursePlan> shown = tab == ApprovedTab ? approved : tab == DeclinedTab ? declined : pending;

            FlowLayoutPanel tabs = AdviserUi.Toolbar(64);
            tabs.Controls.Add(TabButton("PENDING (" + pending.Count + ")", PendingTab));
            tabs.Controls.Add(TabButton("APPROVED (" + approved.Count + ")", ApprovedTab));
            tabs.Controls.Add(TabButton("DECLINED (" + declined.Count + ")", DeclinedTab));

            Control list;
            if (shown.Count == 0)
            {
                list = AdviserUi.Message(AlertKind.Info,
                    tab == PendingTab ? "No plans are waiting for review" : tab == ApprovedTab ? "No approved plans" : "No declined plans",
                    tab == PendingTab ? "Plans your advisees submit appear here." : "Plans appear here after you decide on them.");
            }
            else
            {
                DataGridView grid = AdviserUi.CreateGrid("Student", "Student ID", "Semester", "Courses", "Submitted", "Requisites", "Status");
                foreach (CoursePlan plan in shown)
                {
                    string requisites = "-";
                    if (plan.Status == null)
                    {
                        int unmet = CheckPlan(plan).Count(c => !c.IsEligible);
                        requisites = unmet == 0 ? "All met" : unmet + (unmet == 1 ? " course not met" : " courses not met");
                    }
                    int index = grid.Rows.Add(StudentName(plan), plan.StudentId, SemesterName(plan.SemesterId),
                        plan.CourseIds.Count, plan.SubmittedAt.ToString("d MMM yyyy, HH:mm"), requisites,
                        PlanStatusReport.StatusOf(plan));
                    grid.Rows[index].Tag = plan.Id;
                }
                grid.CellDoubleClick += (sender, e) =>
                {
                    if (e.RowIndex >= 0)
                    {
                        OpenPlan(grid.Rows[e.RowIndex]);
                    }
                };

                BrutalButton review = AdviserUi.PrimaryButton(tab == PendingTab ? "REVIEW PLAN" : "VIEW PLAN", 190);
                review.Location = new Point(0, 4);
                review.Click += (sender, e) => OpenPlan(grid.CurrentRow);
                Panel buttons = new Panel { Dock = DockStyle.Top, Height = 62, BackColor = Theme.Surface };
                buttons.Controls.Add(review);

                Panel listBody = AdviserUi.Surface();
                listBody.Controls.Add(grid);
                listBody.Controls.Add(buttons);
                list = listBody;
            }

            Controls.Add(AdviserUi.Card(
                tab == PendingTab ? "Plans waiting for review" : tab == ApprovedTab ? "Approved plans" : "Declined plans", list));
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

        // every view change disposes the control that raised the event, so it runs after the event
        private void OpenPlan(DataGridViewRow row)
        {
            if (row != null && row.Tag is Guid)
            {
                Guid id = (Guid)row.Tag;
                BeginInvoke((Action)(() => ShowPlan(id)));
            }
        }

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

            AdviserUi.ClearControls(this);
            List<AdviserCourseCheck> checks = CheckPlan(plan);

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

            Panel body = AdviserUi.Surface();
            body.Controls.Add(grid);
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
                body.Controls.Add(buttons);

                int unmet = checks.Count(c => !c.IsEligible);
                if (unmet > 0)
                {
                    body.Controls.Add(AdviserUi.Spacer(10));
                    body.Controls.Add(AdviserUi.Alert(AlertKind.Warning,
                        unmet + (unmet == 1 ? " course doesn't" : " courses don't") + " meet the requisites",
                        "Look at the Requisites column before approving, or modify or decline the plan."));
                }
            }
            else
            {
                bool approved = plan.Status == PlanStatus.Approved;
                body.Controls.Add(AdviserUi.Spacer(10));
                body.Controls.Add(AdviserUi.Alert(approved ? AlertKind.Info : AlertKind.Warning,
                    approved ? "This plan was approved" : "This plan was declined",
                    "Remarks to the student: " + (string.IsNullOrWhiteSpace(plan.AdviserRemarks) ? "none" : plan.AdviserRemarks)));
            }

            BrutalButton back = AdviserUi.SecondaryButton("BACK TO PLANS", 210);
            back.BackColor = Theme.Background;
            back.Click += (sender, e) => BeginInvoke((Action)ShowList);
            Panel toolbar = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = Theme.Background };
            toolbar.Controls.Add(back);

            Controls.Add(AdviserUi.Card("Plan of " + StudentName(plan) + " (" + plan.StudentId + ") for "
                + SemesterName(plan.SemesterId) + " · " + plan.CourseIds.Count + " courses", body));
            Controls.Add(toolbar);
        }

        /// <summary>
        /// Approves, modifies or declines a pending plan. The plan and the student's assignment are
        /// loaded again before the dialog opens and before saving, and the decision is refused if
        /// either changed in the meantime.
        /// </summary>
        private void Decide(CoursePlan shown, Decision decision)
        {
            StudentModel student;
            CoursePlan current = LoadUnchanged(shown, out student);
            if (current == null)
            {
                return;
            }

            string studentName = student.GetFullName();
            string semesterName = SemesterName(current.SemesterId);
            string remarks;
            List<Guid> selected = null;

            if (decision == Decision.Approve)
            {
                using (ApprovePlanDialog dialog = new ApprovePlanDialog(studentName, semesterName,
                    current.CourseIds.Count, CheckPlan(current).Count(c => !c.IsEligible)))
                {
                    if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
                    {
                        return;
                    }
                    remarks = dialog.Remarks;
                }
            }
            else if (decision == Decision.Decline)
            {
                using (DeclinePlanDialog dialog = new DeclinePlanDialog(studentName, semesterName))
                {
                    if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
                    {
                        return;
                    }
                    remarks = dialog.Remarks;
                }
            }
            else
            {
                AdviserEligibility eligibility = new AdviserEligibility(courses, RecordOf(current.StudentId));
                HashSet<Guid> offered;
                if (!offerings.TryGetValue(current.SemesterId, out offered))
                {
                    offered = new HashSet<Guid>();
                }
                // the plan's own courses plus the other offered courses the student could take
                List<AdviserCourse> choices = current.CourseIds
                    .Where(id => courseById.ContainsKey(id))
                    .Select(id => courseById[id])
                    .Concat(eligibility.Choices(offered, student.SpecializationId))
                    .GroupBy(c => c.Id)
                    .Select(g => g.First())
                    .OrderBy(c => c.Code, StringComparer.OrdinalIgnoreCase)
                    .ToList();

                using (ModifyPlanDialog dialog = new ModifyPlanDialog(studentName, semesterName, choices, current.CourseIds, eligibility))
                {
                    if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
                    {
                        return;
                    }
                    selected = dialog.SelectedCourseIds;
                    remarks = dialog.Reason;
                }
            }

            CoursePlan latest = LoadUnchanged(current, out student);
            if (latest == null)
            {
                return;
            }
            latest.AdviserRemarks = remarks;
            if (decision == Decision.Decline)
            {
                latest.Decline();
            }
            else
            {
                latest.Approve();
            }
            if (selected != null)
            {
                foreach (Guid removed in latest.CourseIds.Except(selected).ToList())
                {
                    latest.RemoveCourse(removed);
                }
                foreach (Guid added in selected)
                {
                    latest.AddCourse(added);
                }
            }
            if (!Save(latest, selected != null))
            {
                return;
            }

            string done = decision == Decision.Approve ? "Plan approved"
                : decision == Decision.Decline ? "Plan declined"
                : "Plan changed and approved";
            SetNotice(AlertKind.Info, done, studentName + " will see your decision and remarks for " + semesterName + ".");
            tab = decision == Decision.Decline ? DeclinedTab : ApprovedTab;
            Reload();
            ShowList();
        }

        /// <summary>
        /// Loads the plan again with its courses and checks it is still the same pending submission,
        /// and that its student is still assigned to this adviser. Returns null, after telling the
        /// adviser why and refreshing the list, if not.
        /// </summary>
        private CoursePlan LoadUnchanged(CoursePlan expected, out StudentModel student)
        {
            student = null;
            CoursePlan latest;
            try
            {
                latest = planRepository.GetById(expected.Id);
                if (latest != null)
                {
                    string studentId = latest.StudentId.Trim();
                    student = new AdviserDataRepository().GetAdvisees(adviser.AdviserId)
                        .FirstOrDefault(s => string.Equals((s.StudentId ?? string.Empty).Trim(), studentId, StringComparison.OrdinalIgnoreCase));
                }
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
            else if (latest.SubmittedAt != expected.SubmittedAt || !new HashSet<Guid>(latest.CourseIds).SetEquals(expected.CourseIds))
            {
                problem = "The student changed this plan after it was loaded. Review the new version.";
            }
            else if (student == null)
            {
                problem = "The student is no longer assigned to you.";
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
                // the repository refuses to save over a decision made in the meantime; that is not a database problem
                if (ex is InvalidOperationException && !IsStillPending(plan.Id))
                {
                    SetNotice(AlertKind.Warning, "Your decision wasn't saved",
                        "This plan was approved, declined or deleted just before your decision was saved. The list has been refreshed.");
                }
                else
                {
                    AdviserUi.ShowDataError(FindForm(), "save your decision", ex);
                }
                Reload();
                ShowList();
                return false;
            }
        }

        private bool IsStillPending(Guid planId)
        {
            try
            {
                CoursePlan plan = planRepository.GetById(planId);
                return plan != null && plan.Status == null;
            }
            catch (Exception ex) when (AdviserUi.IsDataError(ex))
            {
                // the database can't be read either, so report it as a database problem
                return true;
            }
        }

        // checks the plan's courses together, so a corequisite in the same plan counts
        private List<AdviserCourseCheck> CheckPlan(CoursePlan plan)
        {
            AdviserEligibility eligibility = new AdviserEligibility(courses, RecordOf(plan.StudentId));
            return eligibility.CheckTogether(plan.CourseIds.Where(id => courseById.ContainsKey(id)).Select(id => courseById[id]).ToList());
        }

        private List<AdviseeRecordEntry> RecordOf(string studentId)
        {
            return records[studentId.Trim()].ToList();
        }

        private string StudentName(CoursePlan plan)
        {
            StudentModel student;
            return advisees.TryGetValue(plan.StudentId.Trim(), out student) ? student.GetFullName() : plan.StudentId;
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

        // shows the notice from the last action once, above the list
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
        }
    }
}
