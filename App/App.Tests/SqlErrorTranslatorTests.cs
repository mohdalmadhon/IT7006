using System;
using App.Data;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace App.Tests
{
    // Tests for translating SQL Server errors into friendly messages
    [TestClass]
    public class SqlErrorTranslatorTests
    {
        [DataTestMethod]
        [DataRow(2627, DataErrorKind.Duplicate)]
        [DataRow(2601, DataErrorKind.Duplicate)]
        [DataRow(547, DataErrorKind.InUse)]
        [DataRow(515, DataErrorKind.InvalidData)]
        [DataRow(8152, DataErrorKind.InvalidData)]
        [DataRow(2628, DataErrorKind.InvalidData)]
        [DataRow(-2, DataErrorKind.Timeout)]
        [DataRow(-1, DataErrorKind.ConnectionFailed)]
        [DataRow(53, DataErrorKind.ConnectionFailed)]
        [DataRow(4060, DataErrorKind.ConnectionFailed)]
        [DataRow(15350, DataErrorKind.ConnectionFailed)]
        [DataRow(12345, DataErrorKind.Unknown)]
        public void Classify_MapsSqlServerErrorNumbers(int number, DataErrorKind expected)
        {
            Assert.AreEqual(expected, SqlErrorTranslator.Classify(number));
        }

        [TestMethod]
        public void MessageFor_IncludesTheActionThatFailed()
        {
            string message = SqlErrorTranslator.MessageFor(DataErrorKind.Duplicate, "add the user");

            StringAssert.Contains(message, "add the user");
            StringAssert.Contains(message, "already exists");
        }

        [TestMethod]
        public void MessageFor_ConnectionFailed_TellsTheUserWhatToCheck()
        {
            string message = SqlErrorTranslator.MessageFor(DataErrorKind.ConnectionFailed, "log in");

            StringAssert.Contains(message, "LocalDB");
            StringAssert.Contains(message, "SCAIS.mdf");
        }

        [TestMethod]
        public void MessageFor_EveryKind_ReturnsAMessage()
        {
            foreach (DataErrorKind kind in Enum.GetValues(typeof(DataErrorKind)))
            {
                Assert.IsFalse(string.IsNullOrWhiteSpace(SqlErrorTranslator.MessageFor(kind, "save")), kind.ToString());
            }
        }

        [TestMethod]
        public void DataAccessException_KeepsKindMessageAndCause()
        {
            InvalidOperationException cause = new InvalidOperationException("low level");

            DataAccessException exception = new DataAccessException(DataErrorKind.Timeout, "friendly", cause);

            Assert.AreEqual(DataErrorKind.Timeout, exception.Kind);
            Assert.AreEqual("friendly", exception.Message);
            Assert.AreSame(cause, exception.InnerException);
        }
    }
}
