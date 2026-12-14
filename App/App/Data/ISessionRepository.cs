using System;
using App.Models;

namespace App.Data
{
    public interface ISessionRepository
    {
        void Add(UserSession session);
        UserSession GetByTokenHash(string tokenHash);
        void Delete(Guid sessionId);
        void DeleteExpired(Guid userId);
    }
}
