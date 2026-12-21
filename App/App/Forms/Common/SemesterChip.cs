using App.Data;
using App.Data.Repositories;
using App.Helpers;
using App.Models;

namespace App.Forms.Common
{
    // Works out the semester name shown in the dashboard chip
    public static class SemesterChip
    {
        public static string ForToday()
        {
            try
            {
                Semester current = new SemesterRepository().GetCurrent();
                return current == null ? string.Empty : current.Name.ToUpperInvariant();
            }
            catch (DataAccessException ex)
            {
                ErrorLogger.Log(ex, "Loading the current semester");
                return string.Empty;
            }
        }
    }
}
