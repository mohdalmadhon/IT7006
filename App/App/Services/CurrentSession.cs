using System;
using App.Models;

namespace App.Services
{
    // Holds the signed-in user and session for the running app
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

        public static void Start(User user, UserSession session)
        {
            User = user;
            Session = session;
        }

        public static void Clear()
        {
            User = null;
            Session = null;
        }
    }
}
