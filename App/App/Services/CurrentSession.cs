using System;
using App.Models;

namespace App.Services
{
    /// <summary>
    /// Holds the signed-in user and session for the running app.
    /// </summary>
    public static class CurrentSession
    {
        public static User User { get; private set; }
        public static UserSession Session { get; private set; }

        public static bool IsActive
        {
            get { return User != null && Session != null && !Session.IsExpired; }
        }

        public static DateTime ExpiresAtLocal
        {
            get { return Session == null ? DateTime.MinValue : Session.ExpiresAtUtc.ToLocalTime(); }
        }

        /// <summary>
        /// Records the user and session after a successful login.
        /// </summary>
        public static void Start(User user, UserSession session)
        {
            User = user;
            Session = session;
        }

        /// <summary>
        /// Forgets the signed-in user after logout.
        /// </summary>
        public static void Clear()
        {
            User = null;
            Session = null;
        }
    }
}
