using System;
using System.Security.Cryptography;
using App.Data;
using App.Data.Repositories;
using App.Helpers;
using App.Models;

namespace App.Services
{
    public class LoginService
    {
        public static readonly TimeSpan SessionLength = TimeSpan.FromHours(24);

        private readonly IUserRepository userRepository;
        private readonly ISessionRepository sessionRepository;
        private readonly ISessionStore sessionStore;

        public LoginService()
            : this(new UserRepository(), new SessionRepository(), new FileSessionStore())
        {
        }

        public LoginService(IUserRepository userRepository, ISessionRepository sessionRepository, ISessionStore sessionStore)
        {
            if (userRepository == null)
            {
                throw new ArgumentNullException(nameof(userRepository));
            }
            if (sessionRepository == null)
            {
                throw new ArgumentNullException(nameof(sessionRepository));
            }
            if (sessionStore == null)
            {
                throw new ArgumentNullException(nameof(sessionStore));
            }
            this.userRepository = userRepository;
            this.sessionRepository = sessionRepository;
            this.sessionStore = sessionStore;
        }

        public User Login(string email, string password)
        {
            if (InputValidator.IsEmpty(email) || string.IsNullOrEmpty(password))
            {
                return null;
            }

            User user = userRepository.GetByEmail(email.Trim());
            if (user == null || !user.CheckPassword(password))
            {
                return null;
            }

            string token = CreateToken();
            UserSession session = new UserSession
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                TokenHash = PasswordHasher.Hash(token),
                ExpiresAtUtc = DateTime.UtcNow.Add(SessionLength)
            };

            sessionRepository.DeleteExpired(user.Id);
            sessionRepository.Add(session);
            sessionStore.Save(token);
            CurrentSession.Start(user, session);
            return user;
        }

        public User RestoreSession(out bool expired)
        {
            expired = false;
            string token = sessionStore.Load();
            if (string.IsNullOrEmpty(token))
            {
                return null;
            }

            UserSession session = sessionRepository.GetByTokenHash(PasswordHasher.Hash(token));
            if (session == null)
            {
                sessionStore.Clear();
                return null;
            }

            if (session.IsExpired)
            {
                sessionRepository.Delete(session.Id);
                sessionStore.Clear();
                expired = true;
                return null;
            }

            User user = userRepository.GetById(session.UserId);
            if (user == null)
            {
                sessionRepository.Delete(session.Id);
                sessionStore.Clear();
                return null;
            }

            CurrentSession.Start(user, session);
            return user;
        }

        public void Logout()
        {
            UserSession session = CurrentSession.Session;
            try
            {
                if (session != null)
                {
                    sessionRepository.Delete(session.Id);
                }
            }
            finally
            {
                sessionStore.Clear();
                CurrentSession.Clear();
            }
        }

        private static string CreateToken()
        {
            byte[] bytes = new byte[32];
            using (RandomNumberGenerator random = RandomNumberGenerator.Create())
            {
                random.GetBytes(bytes);
            }
            return Convert.ToBase64String(bytes);
        }
    }
}
