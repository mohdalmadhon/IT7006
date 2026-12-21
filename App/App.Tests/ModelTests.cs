using System;
using App.Helpers;
using App.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace App.Tests
{
    // Tests for the model classes
    [TestClass]
    public class ModelTests
    {
        [TestMethod]
        public void EachUserSubclass_ReportsItsOwnType()
        {
            Assert.AreEqual(UserType.Student, new Student().Type);
            Assert.AreEqual(UserType.Adviser, new Adviser().Type);
            Assert.AreEqual(UserType.Admin, new Admin().Type);
        }

        [TestMethod]
        public void UserTypeValues_MatchUsersTypeTableIds()
        {
            Assert.AreEqual(1, (int)UserType.Admin);
            Assert.AreEqual(2, (int)UserType.Adviser);
            Assert.AreEqual(3, (int)UserType.Student);
        }

        [TestMethod]
        public void GetFullName_JoinsFirstAndLastName()
        {
            User user = new Student { FirstName = "Fatima", LastName = "Ahmed" };

            Assert.AreEqual("Fatima Ahmed", user.GetFullName());
        }

        [TestMethod]
        public void GetFullName_WithoutLastName_HasNoTrailingSpace()
        {
            User user = new Admin { FirstName = "Sara" };

            Assert.AreEqual("Sara", user.GetFullName());
        }

        [TestMethod]
        public void CheckPassword_WithCorrectPassword_ReturnsTrue()
        {
            User user = new Adviser { PasswordHash = PasswordHasher.Hash("Password123") };

            Assert.IsTrue(user.CheckPassword("Password123"));
        }

        [TestMethod]
        public void CheckPassword_WithWrongPassword_ReturnsFalse()
        {
            User user = new Adviser { PasswordHash = PasswordHasher.Hash("Password123") };

            Assert.IsFalse(user.CheckPassword("password123"));
            Assert.IsFalse(user.CheckPassword(string.Empty));
        }

        [TestMethod]
        public void CheckPassword_WhenNoHashStored_ReturnsFalse()
        {
            User user = new Student();

            Assert.IsFalse(user.CheckPassword("Password123"));
        }

        [TestMethod]
        public void UserSession_WithPastExpiry_IsExpired()
        {
            UserSession session = new UserSession { ExpiresAtUtc = DateTime.UtcNow.AddMinutes(-1) };

            Assert.IsTrue(session.IsExpired);
        }

        [TestMethod]
        public void UserSession_WithFutureExpiry_IsNotExpired()
        {
            UserSession session = new UserSession { ExpiresAtUtc = DateTime.UtcNow.AddHours(24) };

            Assert.IsFalse(session.IsExpired);
        }

        [TestMethod]
        public void Address_ToString_JoinsStreetCityCountry()
        {
            Address address = new Address { Street = "Road 1234", City = "Manama", Country = "Bahrain" };

            Assert.AreEqual("Road 1234, Manama, Bahrain", address.ToString());
        }
    }
}
