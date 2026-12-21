using System;
using App.Helpers;
using App.Models;
using App.Services;
using App.Tests.Fakes;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace App.Tests
{
    // Tests for login, session restore and logout using fake repositories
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

        // Creates the fakes and the login service for each test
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

        [TestCleanup]
        public void TearDown()
        {
            CurrentSession.Clear();
        }

        [TestMethod]
        public void Login_WithCorrectPassword_ReturnsTheUser()
        {
            User user = service.Login(FatimaEmail, Password);

            Assert.AreSame(fatima, user);
        }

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

        [TestMethod]
        public void Login_StoresTheTokenLocallyAndOnlyItsHashInTheDatabase()
        {
            service.Login(FatimaEmail, Password);

            Assert.IsFalse(string.IsNullOrEmpty(store.Token));
            Assert.AreEqual(PasswordHasher.Hash(store.Token), sessions.Sessions[0].TokenHash);
            Assert.AreNotEqual(store.Token, sessions.Sessions[0].TokenHash);
        }

        [TestMethod]
        public void Login_CreatesADifferentTokenEachTime()
        {
            service.Login(FatimaEmail, Password);
            string first = store.Token;
            service.Login(FatimaEmail, Password);

            Assert.AreNotEqual(first, store.Token);
        }

        [TestMethod]
        public void Login_SetsTheCurrentSession()
        {
            service.Login(FatimaEmail, Password);

            Assert.AreSame(fatima, CurrentSession.User);
            Assert.IsTrue(CurrentSession.IsActive);
        }

        [TestMethod]
        public void Login_IgnoresEmailCaseAndSurroundingSpaces()
        {
            User user = service.Login("  FATIMA.Ahmed@bit.edu.bh ", Password);

            Assert.AreSame(fatima, user);
        }

        [TestMethod]
        public void Login_WithWrongPassword_ReturnsNullAndStartsNoSession()
        {
            User user = service.Login(FatimaEmail, "WrongPassword1");

            Assert.IsNull(user);
            Assert.AreEqual(0, sessions.Sessions.Count);
            Assert.IsNull(store.Token);
            Assert.IsNull(CurrentSession.User);
        }

        [TestMethod]
        public void Login_WithUnknownEmail_ReturnsNull()
        {
            Assert.IsNull(service.Login("nobody@bit.edu.bh", Password));
        }

        [TestMethod]
        public void Login_WithEmptyInput_ReturnsNullWithoutQueryingTheDatabase()
        {
            Assert.IsNull(service.Login(string.Empty, Password));
            Assert.IsNull(service.Login("   ", Password));
            Assert.IsNull(service.Login(FatimaEmail, string.Empty));
            Assert.AreEqual(0, users.GetByEmailCalls);
        }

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

        [TestMethod]
        public void RestoreSession_WithNoSavedToken_ReturnsNull()
        {
            bool expired;
            User user = service.RestoreSession(out expired);

            Assert.IsNull(user);
            Assert.IsFalse(expired);
        }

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

        [TestMethod]
        public void Logout_WithoutASession_DoesNotThrow()
        {
            service.Logout();

            Assert.IsNull(CurrentSession.User);
        }

        [TestMethod]
        public void Constructor_RejectsMissingDependencies()
        {
            Assert.ThrowsException<ArgumentNullException>(() => new LoginService(null, sessions, store));
            Assert.ThrowsException<ArgumentNullException>(() => new LoginService(users, null, store));
            Assert.ThrowsException<ArgumentNullException>(() => new LoginService(users, sessions, null));
        }
    }
}
