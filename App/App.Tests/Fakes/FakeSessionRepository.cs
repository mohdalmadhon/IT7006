using System;
using System.Collections.Generic;
using System.Linq;
using App.Data;
using App.Models;

namespace App.Tests.Fakes
{
    // In-memory session repository used by the login tests
    public class FakeSessionRepository : ISessionRepository
    {
        public List<UserSession> Sessions { get; } = new List<UserSession>();

        public List<Guid> ExpiredSessionsClearedFor { get; } = new List<Guid>();

        public void Add(UserSession session)
        {
            Sessions.Add(session);
        }

        public UserSession GetByTokenHash(string tokenHash)
        {
            return Sessions.FirstOrDefault(s => s.TokenHash == tokenHash);
        }

        public void Delete(Guid sessionId)
        {
            Sessions.RemoveAll(s => s.Id == sessionId);
        }

        public void DeleteExpired(Guid userId)
        {
            ExpiredSessionsClearedFor.Add(userId);
            Sessions.RemoveAll(s => s.UserId == userId && s.IsExpired);
        }
    }
}
