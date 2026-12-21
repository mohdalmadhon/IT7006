using System.Collections.Generic;
using System.Linq;
using App.Models;

namespace App.Rules
{
    // The outcome of checking one course: whether it is eligible, why it is blocked, and each requisite check
    public class EligibilityResult
    {
        public EligibilityResult(Course course, string blockedReason, IEnumerable<RequisiteCheck> checks)
        {
            Course = course;
            BlockedReason = blockedReason;
            Checks = (checks ?? Enumerable.Empty<RequisiteCheck>()).ToList();
        }

        public Course Course { get; }

        public string BlockedReason { get; }

        public List<RequisiteCheck> Checks { get; }

        public bool IsEligible
        {
            get { return BlockedReason == null && Checks.All(c => c.IsMet); }
        }

        public bool PrerequisitesMet
        {
            get { return BlockedReason == null && Prerequisites.All(c => c.IsMet); }
        }

        public bool CorequisitesMet
        {
            get { return Corequisites.All(c => c.IsMet); }
        }

        public IEnumerable<RequisiteCheck> Prerequisites
        {
            get { return Checks.Where(c => c.Requisite.Type == RequisiteType.Prerequisite); }
        }

        public IEnumerable<RequisiteCheck> Corequisites
        {
            get { return Checks.Where(c => c.Requisite.Type == RequisiteType.Corequisite); }
        }

        public IEnumerable<RequisiteCheck> Missing
        {
            get { return Checks.Where(c => !c.IsMet); }
        }

        public string Summary
        {
            get
            {
                if (BlockedReason != null)
                {
                    return BlockedReason;
                }
                RequisiteCheck first = Missing.FirstOrDefault();
                return first == null ? "All requirements met" : first.Message;
            }
        }
    }
}
