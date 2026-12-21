using System;
using System.Windows.Forms;
using App.Helpers;

namespace App.Models
{
    // Base class for every user
    public abstract class User
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string PasswordHash { get; set; }
        public Address Address { get; set; }

        public abstract UserType Type { get; }

        public string GetFullName()
        {
            return (FirstName + " " + LastName).Trim();
        }

        public bool CheckPassword(string password)
        {
            return PasswordHasher.Verify(password, PasswordHash);
        }

        public abstract Form OpenDashboard();
    }
}
