using System;
using App.Helpers;
using App.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace App.Tests
{
    /// <summary>
    /// Tests for the model classes.
    /// </summary>
    [TestClass]
    public class ModelTests
    {
        /// <summary>
        /// Checks EachUserSubclass: reports its own type.
        /// </summary>
        [TestMethod]
        public void EachUserSubclass_ReportsItsOwnType()
        {
            Assert.AreEqual(UserType.Student, new Student().Type);
            Assert.AreEqual(UserType.Adviser, new Adviser().Type);
            Assert.AreEqual(UserType.Admin, new Admin().Type);
        }

        /// <summary>
        /// Checks UserTypeValues: match users type table ids.
        /// </summary>
        [TestMethod]
        public void UserTypeValues_MatchUsersTypeTableIds()
        {
            Assert.AreEqual(1, (int)UserType.Admin);
            Assert.AreEqual(2, (int)UserType.Adviser);
            Assert.AreEqual(3, (int)UserType.Student);
        }

        /// <summary>
        /// Checks GetFullName: joins first and last name.
        /// </summary>
        [TestMethod]
        public void GetFullName_JoinsFirstAndLastName()
        {
            User user = new Student { FirstName = "Fatima", LastName = "Ahmed" };

            Assert.AreEqual("Fatima Ahmed", user.GetFullName());
        }

        /// <summary>
        /// Checks GetFullName: without last name, has no trailing space.
        /// </summary>
        [TestMethod]
        public void GetFullName_WithoutLastName_HasNoTrailingSpace()
        {
            User user = new Admin { FirstName = "Sara" };

            Assert.AreEqual("Sara", user.GetFullName());
        }

        /// <summary>
        /// Checks CheckPassword: with correct password, returns true.
        /// </summary>
        [TestMethod]
        public void CheckPassword_WithCorrectPassword_ReturnsTrue()
        {
            User user = new Adviser { PasswordHash = PasswordHasher.Hash("Password123") };

            Assert.IsTrue(user.CheckPassword("Password123"));
        }

        /// <summary>
        /// Checks CheckPassword: with wrong password, returns false.
        /// </summary>
        [TestMethod]
        public void CheckPassword_WithWrongPassword_ReturnsFalse()
        {
            User user = new Adviser { PasswordHash = PasswordHasher.Hash("Password123") };

            Assert.IsFalse(user.CheckPassword("password123"));
            Assert.IsFalse(user.CheckPassword(string.Empty));
        }

        /// <summary>
        /// Checks CheckPassword: when no hash stored, returns false.
        /// </summary>
        [TestMethod]
        public void CheckPassword_WhenNoHashStored_ReturnsFalse()
        {
            User user = new Student();

            Assert.IsFalse(user.CheckPassword("Password123"));
        }

        /// <summary>
        /// Checks UserSession: with past expiry, is expired.
        /// </summary>
        [TestMethod]
        public void UserSession_WithPastExpiry_IsExpired()
        {
            UserSession session = new UserSession { ExpiresAtUtc = DateTime.UtcNow.AddMinutes(-1) };

            Assert.IsTrue(session.IsExpired);
        }

        /// <summary>
        /// Checks UserSession: with future expiry, is not expired.
        /// </summary>
        [TestMethod]
        public void UserSession_WithFutureExpiry_IsNotExpired()
        {
            UserSession session = new UserSession { ExpiresAtUtc = DateTime.UtcNow.AddHours(24) };

            Assert.IsFalse(session.IsExpired);
        }

        /// <summary>
        /// Checks Address: to string, joins street city country.
        /// </summary>
        [TestMethod]
        public void Address_ToString_JoinsStreetCityCountry()
        {
            Address address = new Address { Street = "Road 1234", City = "Manama", Country = "Bahrain" };

            Assert.AreEqual("Road 1234, Manama, Bahrain", address.ToString());
        }
    }
}
