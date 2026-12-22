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
                grid.CellDoubleClick
