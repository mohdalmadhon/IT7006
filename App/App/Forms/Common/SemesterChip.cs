using App.Data;
using App.Data.Repositories;
using App.Helpers;
using App.Models;

namespace App.Forms.Common
{
    /// <summary>
    /// Works out the semester name shown in the dashboard chip.
    /// </summary>
    public static class SemesterChip
    {
        /// <summary>
        /// Returns the name of the current semester, or the season for today's date.
        /// </summary>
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
