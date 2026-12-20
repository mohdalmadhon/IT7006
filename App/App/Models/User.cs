using System;
using System.Windows.Forms;
using App.Helpers;

namespace App.Models
{
    /// <summary>
    /// Base class for every user. Each role is a subclass that opens its own dashboard ("is-a" relationship).
    /// </summary>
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

        /// <summary>
        /// Returns the first and last name joined by a space.
        /// </summary>
        public string GetFullName()
        {
            return (FirstName + " " + LastName).Trim();
        }

        /// <summary>
        /// Returns true if the password matches the stored hash.
        /// </summary>
        public bool CheckPassword(string password)
        {
            return PasswordHasher.Verify(password, PasswordHash);
        }

        /// <summary>
        /// Opens the dashboard for this user's role. Each subclass returns its own dashboard, so the login screen never checks the role.
        /// </summary>
        public abstract Form OpenDashboard();
    }
}
