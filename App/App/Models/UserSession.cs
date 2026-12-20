using System;

namespace App.Models
{
    /// <summary>
    /// A login session stored in the database. Only a hash of the token is kept.
    /// </summary>
    public class UserSession
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string TokenHash { get; set; }
        public DateTime ExpiresAtUtc { get; set; }

        public bool IsExpired
        {
            get { return ExpiresAtUtc <= DateTime.UtcNow; }
        }
    }
}
