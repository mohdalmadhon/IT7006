using System;
using System.Security.Cryptography;
using App.Data;
using App.Data.Repositories;
using App.Helpers;
using App.Models;

namespace App.Services
{
    /// <summary>
    /// Handles login, logout and restoring a saved 24-hour session.
    /// </summary>
    public class LoginService
    {
        public static readonly TimeSpan SessionLength = TimeSpan.FromHours(24);

        private readonly IUserRepository userRepository;
        private readonly ISessionRepository sessionRepository;
        private readonly ISessionStore sessionStore;

        /// <summary>
        /// Creates the service with the real database repositories and file session store.
        /// </summary>
        public LoginService()
            : this(new UserRepository(), new SessionRepository(), new FileSessionStore())
        {
        }

        /// <summary>
        /// Creates the service with the given repositories and store (used by tests).
        /// </summary>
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

        /// <summary>
        /// Checks the email and password, starts a 24-hour session and returns the user, or null if the login fails.
        /// </summary>
        public User Login(string email, string password)
        {
            if (InputValidator.IsEmpty(email) || string.IsNullOrEmpty(password))
            {
                return null;
            }

            // The same message is shown for an unknown email and a wrong password, so attackers can't tell which accounts exist.
            User user = userRepository.GetByEmail(email.Trim());
            if (user == null || !user.CheckPassword(password))
            {
                return null;
            }

            // The random token is saved on this computer; only its SHA-256 hash goes to the database.
            string token = CreateToken();
            UserSession session = new UserSession
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                TokenHash = PasswordHasher.Hash(token),
                ExpiresAtUtc = DateTime.UtcNow.Add(SessionLength)
            };

            // Clean up the user's old sessions before adding the new one.
            sessionRepository.DeleteExpired(user.Id);
            sessionRepository.Add(session);
            sessionStore.Save(token);
            CurrentSession.Start(user, session);
            return user;
        }

        /// <summary>
        /// Restores the session saved on this computer. expired is true if it existed but has run out.
        /// </summary>
        public User RestoreSession(out bool expired)
        {
            expired = false;
            string token = sessionStore.Load();
            if (string.IsNullOrEmpty(token))
            {
                return null;
            }

            // Look up the saved token by its hash, the same way it was stored at login.
            UserSession session = sessionRepository.GetByTokenHash(PasswordHasher.Hash(token));
            if (session == null)
            {
                sessionStore.Clear();
                return null;
            }

            // Sessions last 24 hours; an expired one is removed and the user must log in again.
            if (session.IsExpired)
            {
                sessionRepository.Delete(session.Id);
                sessionStore.Clear();
                expired = true;
                return null;
            }

            // The account may have been deleted by an administrator since the session started.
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

        /// <summary>
        /// Ends the current session in the database and on this computer.
        /// </summary>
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
            // Always forget the session on this computer, even if the database could not be reached.
            finally
            {
                sessionStore.Clear();
                CurrentSession.Clear();
            }
        }

        /// <summary>
        /// Creates a random session token.
        /// </summary>
        private static string CreateToken()
        {
            // 32 random bytes from a cryptographic generator, so tokens can't be guessed.
            byte[] bytes = new byte[32];
            using (RandomNumberGenerator random = RandomNumberGenerator.Create())
            {
                random.GetBytes(bytes);
            }
            return Convert.ToBase64String(bytes);
        }
    }
}
