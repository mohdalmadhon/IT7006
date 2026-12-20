using System;
using System.Collections.Generic;
using System.Linq;
using App.Data;
using App.Models;

namespace App.Tests.Fakes
{
    /// <summary>
    /// In-memory session repository used by the login tests.
    /// </summary>
    public class FakeSessionRepository : ISessionRepository
    {
        public List<UserSession> Sessions { get; } = new List<UserSession>();

        public List<Guid> ExpiredSessionsClearedFor { get; } = new List<Guid>();

        /// <summary>
        /// Saves a session in memory.
        /// </summary>
        public void Add(UserSession session)
        {
            Sessions.Add(session);
        }

        /// <summary>
        /// Returns the session with the given token hash.
        /// </summary>
        public UserSession GetByTokenHash(string tokenHash)
        {
            return Sessions.FirstOrDefault(s => s.TokenHash == tokenHash);
        }

        /// <summary>
        /// Removes a session.
        /// </summary>
        public void Delete(Guid sessionId)
        {
            Sessions.RemoveAll(s => s.Id == sessionId);
        }

        /// <summary>
        /// Removes a user's expired sessions and records the call.
        /// </summary>
        public void DeleteExpired(Guid userId)
        {
            ExpiredSessionsClearedFor.Add(userId);
            Sessions.RemoveAll(s => s.UserId == userId && s.IsExpired);
        }
    }
}
