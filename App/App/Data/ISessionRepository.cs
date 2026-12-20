using System;
using App.Models;

namespace App.Data
{
    /// <summary>
    /// Stores login sessions. Kept separate because sessions are never listed or edited.
    /// </summary>
    public interface ISessionRepository
    {
        /// <summary>
        /// Saves a new session.
        /// </summary>
        void Add(UserSession session);
        /// <summary>
        /// Returns the session with the given token hash, or null.
        /// </summary>
        UserSession GetByTokenHash(string tokenHash);
        /// <summary>
        /// Deletes one session.
        /// </summary>
        void Delete(Guid sessionId);
        /// <summary>
        /// Deletes a user's expired sessions.
        /// </summary>
        void DeleteExpired(Guid userId);
    }
}
