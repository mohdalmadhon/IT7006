using System;
using App.Helpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace App.Tests
{
    /// <summary>
    /// Tests for the input validation rules.
    /// </summary>
    [TestClass]
    public class InputValidatorTests
    {
        /// <summary>
        /// Checks IsValidEmail: accepts valid addresses.
        /// </summary>
        [DataTestMethod]
        [DataRow("fatima.ahmed@bit.edu.bh")]
        [DataRow("  hassan.ali@bit.edu.bh  ")]
        [DataRow("a@b.co")]
        public void IsValidEmail_AcceptsValidAddresses(string email)
        {
            Assert.IsTrue(InputValidator.IsValidEmail(email));
        }

        /// <summary>
        /// Checks IsValidEmail: rejects invalid addresses.
        /// </summary>
        [DataTestMethod]
        [DataRow("")]
        [DataRow("   ")]
        [DataRow((string)null)]
        [DataRow("fatima")]
        [DataRow("fatima@bit")]
        [DataRow("fatima ahmed@bit.edu.bh")]
        [DataRow("@bit.edu.bh")]
        public void IsValidEmail_RejectsInvalidAddresses(string email)
        {
            Assert.IsFalse(InputValidator.IsValidEmail(email));
        }

        /// <summary>
        /// Checks IsValidPhone: accepts bahrain numbers.
        /// </summary>
        [DataTestMethod]
        [DataRow("+97333000001")]
        [DataRow("+973 3300 0001")]
        [DataRow("+973-3300-0001")]
        public void IsValidPhone_AcceptsBahrainNumbers(string phone)
        {
            Assert.IsTrue(InputValidator.IsValidPhone(phone));
        }

        /// <summary>
        /// Checks IsValidPhone: rejects other numbers.
        /// </summary>
        [DataTestMethod]
        [DataRow("")]
        [DataRow("33000001")]
        [DataRow("+9733300001")]
        [DataRow("+97433000001")]
        [DataRow("+973330000012")]
        public void IsValidPhone_RejectsOtherNumbers(string phone)
        {
            Assert.IsFalse(InputValidator.IsValidPhone(phone));
        }

        /// <summary>
        /// Checks IsValidPersonId: accepts year zero number format.
        /// </summary>
        [DataTestMethod]
        [DataRow("202301234")]
        [DataRow("202001001")]
        public void IsValidPersonId_AcceptsYearZeroNumberFormat(string id)
        {
            Assert.IsTrue(InputValidator.IsValidPersonId(id));
        }

        /// <summary>
        /// Checks IsValidPersonId: rejects wrong format.
        /// </summary>
        [DataTestMethod]
        [DataRow("")]
        [DataRow("2023012345")]
        [DataRow("202311234")]
        [DataRow("199901234")]
        [DataRow("abcd01234")]
        public void IsValidPersonId_RejectsWrongFormat(string id)
        {
            Assert.IsFalse(InputValidator.IsValidPersonId(id));
        }

        /// <summary>
        /// Checks IsValidPersonId: rejects future year.
        /// </summary>
        [TestMethod]
        public void IsValidPersonId_RejectsFutureYear()
        {
            string nextYear = (DateTime.Today.Year + 1) + "01234";

            Assert.IsFalse(InputValidator.IsValidPersonId(nextYear));
        }

        /// <summary>
        /// Checks IsValidCourseCode: checks two letters and four digits.
        /// </summary>
        [DataTestMethod]
        [DataRow("IT6002", true)]
        [DataRow("MA5002", true)]
        [DataRow("it6002", false)]
        [DataRow("IT602", false)]
        [DataRow("IT60021", false)]
        [DataRow("6002IT", false)]
        public void IsValidCourseCode_ChecksTwoLettersAndFourDigits(string code, bool expected)
        {
            Assert.AreEqual(expected, InputValidator.IsValidCourseCode(code));
        }

        /// <summary>
        /// Checks IsValidName: checks letters and length.
        /// </summary>
        [DataTestMethod]
        [DataRow("Fatima", true)]
        [DataRow("Al-Madhoon", true)]
        [DataRow("O'Neil", true)]
        [DataRow("", false)]
        [DataRow("1Fatima", false)]
        [DataRow("Fatima2", false)]
        [DataRow("Abcdefghijklmnop", false)]
        public void IsValidName_ChecksLettersAndLength(string name, bool expected)
        {
            Assert.AreEqual(expected, InputValidator.IsValidName(name));
        }

        /// <summary>
        /// Checks IsStrongPassword: needs length case and digit.
        /// </summary>
        [DataTestMethod]
        [DataRow("Password123", true)]
        [DataRow("password123", false)]
        [DataRow("PASSWORD123", false)]
        [DataRow("Password", false)]
        [DataRow("Pa1", false)]
        [DataRow(null, false)]
        public void IsStrongPassword_NeedsLengthCaseAndDigit(string password, bool expected)
        {
            Assert.AreEqual(expected, InputValidator.IsStrongPassword(password));
        }

        /// <summary>
        /// Checks IsValidDateOfBirth: accepts adults and rejects children or impossible ages.
        /// </summary>
        [TestMethod]
        public void IsValidDateOfBirth_AcceptsAdultsAndRejectsChildrenOrImpossibleAges()
        {
            DateTime today = DateTime.Today;

            Assert.IsTrue(InputValidator.IsValidDateOfBirth(today.AddYears(-20)));
            Assert.IsFalse(InputValidator.IsValidDateOfBirth(today.AddYears(-10)));
            Assert.IsFalse(InputValidator.IsValidDateOfBirth(today.AddYears(-101)));
        }

        /// <summary>
        /// Checks HasMaxLength: compares trimmed length.
        /// </summary>
        [TestMethod]
        public void HasMaxLength_ComparesTrimmedLength()
        {
            Assert.IsTrue(InputValidator.HasMaxLength(null, 3));
            Assert.IsTrue(InputValidator.HasMaxLength(" abc ", 3));
            Assert.IsFalse(InputValidator.HasMaxLength("abcd", 3));
        }
    }
}
