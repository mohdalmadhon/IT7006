using System;
using App.Helpers;
using App.Models;
using App.Services;
using App.Tests.Fakes;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace App.Tests
{
    /// <summary>
    /// Tests for login, session restore and logout using fake repositories.
    /// </summary>
    [TestClass]
    public class LoginServiceTests
    {
        private const string Password = "Password123";
        private const string FatimaEmail = "fatima.ahmed@bit.edu.bh";

        private FakeUserRepository users;
        private FakeSessionRepository sessions;
        private FakeSessionStore store;
        private LoginService service;
        private Student fatima;

        /// <summary>
        /// Creates the fakes and the login service for each test.
        /// </summary>
        [TestInitialize]
        public void SetUp()
        {
            users = new FakeUserRepository();
            sessions = new FakeSessionRepository();
            store = new FakeSessionStore();
            fatima = new Student
            {
                Id = Guid.NewGuid(),
                FirstName = "Fatima",
                LastName = "Ahmed",
                Email = FatimaEmail,
                PasswordHash = PasswordHasher.Hash(Password),
                StudentId = "202301234"
            };
            users.Users.Add(fatima);
            service = new LoginService(users, sessions, store);
            CurrentSession.Clear();
        }

        /// <summary>
        /// Clears the current session after each test.
        /// </summary>
        [TestCleanup]
        public void TearDown()
        {
            CurrentSession.Clear();
        }

        /// <summary>
        /// Checks Login: with correct password, returns the user.
        /// </summary>
        [TestMethod]
        public void Login_WithCorrectPassword_ReturnsTheUser()
        {
            User user = service.Login(FatimaEmail, Password);

            Assert.AreSame(fatima, user);
        }

        /// <summary>
        /// Checks Login: with correct password, starts atwenty four hour session.
        /// </summary>
        [TestMethod]
        public void Login_WithCorrectPassword_StartsATwentyFourHourSession()
        {
            service.Login(FatimaEmail, Password);

            Assert.AreEqual(1, sessions.Sessions.Count);
            UserSession session = sessions.Sessions[0];
            Assert.AreEqual(fatima.Id, session.UserId);
            double minutesOff = Math.Abs((session.ExpiresAtUtc - DateTime.UtcNow.AddHours(24)).TotalMinutes);
            Assert.IsTrue(minutesOff < 1, "Session should expire 24 hours from now.");
        }

        /// <summary>
        /// Checks Login: stores the token locally and only its hash in the database.
        /// </summary>
        [TestMethod]
        public void Login_StoresTheTokenLocallyAndOnlyItsHashInTheDatabase()
        {
            service.Login(FatimaEmail, Password);

            Assert.IsFalse(string.IsNullOrEmpty(store.Token));
            Assert.AreEqual(PasswordHasher.Hash(store.Token), sessions.Sessions[0].TokenHash);
            Assert.AreNotEqual(store.Token, sessions.Sessions[0].TokenHash);
        }

        /// <summary>
        /// Checks Login: creates adifferent token each time.
        /// </summary>
        [TestMethod]
        public void Login_CreatesADifferentTokenEachTime()
        {
            service.Login(FatimaEmail, Password);
            string first = store.Token;
            service.Login(FatimaEmail, Password);

            Assert.AreNotEqual(first, store.Token);
        }

        /// <summary>
        /// Checks Login: sets the current session.
        /// </summary>
        [TestMethod]
        public void Login_SetsTheCurrentSession()
        {
            service.Login(FatimaEmail, Password);

            Assert.AreSame(fatima, CurrentSession.User);
            Assert.IsTrue(CurrentSession.IsActive);
        }

        /// <summary>
        /// Checks Login: ignores email case and surrounding spaces.
        /// </summary>
        [TestMethod]
        public void Login_IgnoresEmailCaseAndSurroundingSpaces()
        {
            User user = service.Login("  FATIMA.Ahmed@bit.edu.bh ", Password);

            Assert.AreSame(fatima, user);
        }

        /// <summary>
        /// Checks Login: with wrong password, returns null and starts no session.
        /// </summary>
        [TestMethod]
        public void Login_WithWrongPassword_ReturnsNullAndStartsNoSession()
        {
            User user = service.Login(FatimaEmail, "WrongPassword1");

            Assert.IsNull(user);
            Assert.AreEqual(0, sessions.Sessions.Count);
            Assert.IsNull(store.Token);
            Assert.IsNull(CurrentSession.User);
        }

        /// <summary>
        /// Checks Login: with unknown email, returns null.
        /// </summary>
        [TestMethod]
        public void Login_WithUnknownEmail_ReturnsNull()
        {
            Assert.IsNull(service.Login("nobody@bit.edu.bh", Password));
        }

        /// <summary>
        /// Checks Login: with empty input, returns null without querying the database.
        /// </summary>
        [TestMethod]
        public void Login_WithEmptyInput_ReturnsNullWithoutQueryingTheDatabase()
        {
            Assert.IsNull(service.Login(string.Empty, Password));
            Assert.IsNull(service.Login("   ", Password));
            Assert.IsNull(service.Login(FatimaEmail, string.Empty));
            Assert.AreEqual(0, users.GetByEmailCalls);
        }

        /// <summary>
        /// Checks Login: clears the users expired sessions.
        /// </summary>
        [TestMethod]
        public void Login_ClearsTheUsersExpiredSessions()
        {
            sessions.Sessions.Add(new UserSession
            {
                Id = Guid.NewGuid(),
                UserId = fatima.Id,
                TokenHash = "old",
                ExpiresAtUtc = DateTime.UtcNow.AddDays(-2)
            });

            service.Login(FatimaEmail, Password);

            CollectionAssert.Contains(sessions.ExpiredSessionsClearedFor, fatima.Id);
            Assert.AreEqual(1, sessions.Sessions.Count);
        }

        /// <summary>
        /// Checks Login: works for every role.
        /// </summary>
        [TestMethod]
        public void Login_WorksForEveryRole()
        {
            Adviser hassan = new Adviser { Id = Guid.NewGuid(), Email = "hassan.ali@bit.edu.bh", PasswordHash = PasswordHasher.Hash(Password) };
            Admin sara = new Admin { Id = Guid.NewGuid(), Email = "sara.jaffar@bit.edu.bh", PasswordHash = PasswordHasher.Hash(Password) };
            users.Users.Add(hassan);
            users.Users.Add(sara);

            Assert.IsInstanceOfType(service.Login(FatimaEmail, Password), typeof(Student));
            Assert.IsInstanceOfType(service.Login("hassan.ali@bit.edu.bh", Password), typeof(Adviser));
            Assert.IsInstanceOfType(service.Login("sara.jaffar@bit.edu.bh", Password), typeof(Admin));
        }

        /// <summary>
        /// Checks RestoreSession: with valid saved token, returns the user.
        /// </summary>
        [TestMethod]
        public void RestoreSession_WithValidSavedToken_ReturnsTheUser()
        {
            service.Login(FatimaEmail, Password);
            CurrentSession.Clear();
            LoginService reopenedApp = new LoginService(users, sessions, store);

            bool expired;
            User user = reopenedApp.RestoreSession(out expired);

            Assert.AreSame(fatima, user);
            Assert.IsFalse(expired);
            Assert.AreSame(fatima, CurrentSession.User);
        }

        /// <summary>
        /// Checks RestoreSession: with no saved token, returns null.
        /// </summary>
        [TestMethod]
        public void RestoreSession_WithNoSavedToken_ReturnsNull()
        {
            bool expired;
            User user = service.RestoreSession(out expired);

            Assert.IsNull(user);
            Assert.IsFalse(expired);
        }

        /// <summary>
        /// Checks RestoreSession: after twenty four hours, reports expired and cleans up.
        /// </summary>
        [TestMethod]
        public void RestoreSession_AfterTwentyFourHours_ReportsExpiredAndCleansUp()
        {
            service.Login(FatimaEmail, Password);
            sessions.Sessions[0].ExpiresAtUtc = DateTime.UtcNow.AddMinutes(-1);

            bool expired;
            User user = service.RestoreSession(out expired);

            Assert.IsNull(user);
            Assert.IsTrue(expired);
            Assert.AreEqual(0, sessions.Sessions.Count);
            Assert.IsNull(store.Token);
        }

        /// <summary>
        /// Checks RestoreSession: with unknown token, clears the saved token.
        /// </summary>
        [TestMethod]
        public void RestoreSession_WithUnknownToken_ClearsTheSavedToken()
        {
            store.Token = "not-a-real-token";

            bool expired;
            User user = service.RestoreSession(out expired);

            Assert.IsNull(user);
            Assert.IsFalse(expired);
            Assert.IsNull(store.Token);
        }

        /// <summary>
        /// Checks RestoreSession: when the user was deleted, ends the session.
        /// </summary>
        [TestMethod]
        public void RestoreSession_WhenTheUserWasDeleted_EndsTheSession()
        {
            service.Login(FatimaEmail, Password);
            users.Users.Clear();

            bool expired;
            User user = service.RestoreSession(out expired);

            Assert.IsNull(user);
            Assert.AreEqual(0, sessions.Sessions.Count);
            Assert.IsNull(store.Token);
        }

        /// <summary>
        /// Checks Logout: ends the session everywhere.
        /// </summary>
        [TestMethod]
        public void Logout_EndsTheSessionEverywhere()
        {
            service.Login(FatimaEmail, Password);

            service.Logout();

            Assert.AreEqual(0, sessions.Sessions.Count);
            Assert.IsNull(store.Token);
            Assert.IsNull(CurrentSession.User);
            Assert.IsFalse(CurrentSession.IsActive);
        }

        /// <summary>
        /// Checks Logout: without asession, does not throw.
        /// </summary>
        [TestMethod]
        public void Logout_WithoutASession_DoesNotThrow()
        {
            service.Logout();

            Assert.IsNull(CurrentSession.User);
        }

        /// <summary>
        /// Checks Constructor: rejects missing dependencies.
        /// </summary>
        [TestMethod]
        public void Constructor_RejectsMissingDependencies()
        {
            Assert.ThrowsException<ArgumentNullException>(() => new LoginService(null, sessions, store));
            Assert.ThrowsException<ArgumentNullException>(() => new LoginService(users, null, store));
            Assert.ThrowsException<ArgumentNullException>(() => new LoginService(users, sessions, null));
        }
    }
}
