using System;

namespace App.Models
{
    // A university department that advisers belong to
    public class Department
    {
        public Guid Id { get; set; }
        public string Name { get; set; }

        public override string ToString()
        {
            return Name;
        }
    }
}
