using System;

namespace App.Models
{
    /// <summary>
    /// A university department that advisers belong to.
    /// </summary>
    public class Department
    {
        public Guid Id { get; set; }
        public string Name { get; set; }

        /// <summary>
        /// Returns the department name.
        /// </summary>
        public override string ToString()
        {
            return Name;
        }
    }
}
