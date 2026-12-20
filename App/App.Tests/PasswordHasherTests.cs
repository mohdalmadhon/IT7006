using App.Helpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace App.Tests
{
    /// <summary>
    /// Tests for password hashing.
    /// </summary>
    [TestClass]
    public class PasswordHasherTests
    {
        private const string SeedPasswordHash = "008C70392E3ABFBD0FA47BBC2ED96AA99BD49E159727FCBA0F2E6ABEB3A9D601";

        /// <summary>
        /// Checks Hash: matches the hash used in the seed script.
        /// </summary>
        [TestMethod]
        public void Hash_MatchesTheHashUsedInTheSeedScript()
        {
            Assert.AreEqual(SeedPasswordHash, PasswordHasher.Hash("Password123"));
        }

        /// <summary>
        /// Checks Hash: returns sixty four uppercase hex characters.
        /// </summary>
        [TestMethod]
        public void Hash_ReturnsSixtyFourUppercaseHexCharacters()
        {
            string hash = PasswordHasher.Hash("anything");

            Assert.AreEqual(64, hash.Length);
            StringAssert.Matches(hash, new System.Text.RegularExpressions.Regex("^[0-9A-F]{64}$"));
        }

        /// <summary>
        /// Checks Hash: is the same for the same input.
        /// </summary>
        [TestMethod]
        public void Hash_IsTheSameForTheSameInput()
        {
            Assert.AreEqual(PasswordHasher.Hash("Password123"), PasswordHasher.Hash("Password123"));
        }

        /// <summary>
        /// Checks Hash: is different for different inputs.
        /// </summary>
        [TestMethod]
        public void Hash_IsDifferentForDifferentInputs()
        {
            Assert.AreNotEqual(PasswordHasher.Hash("Password123"), PasswordHasher.Hash("Password124"));
        }

        /// <summary>
        /// Checks Hash: treats null as empty string.
        /// </summary>
        [TestMethod]
        public void Hash_TreatsNullAsEmptyString()
        {
            Assert.AreEqual(PasswordHasher.Hash(string.Empty), PasswordHasher.Hash(null));
        }

        /// <summary>
        /// Checks Verify: ignores the case of the stored hash.
        /// </summary>
        [TestMethod]
        public void Verify_IgnoresTheCaseOfTheStoredHash()
        {
            Assert.IsTrue(PasswordHasher.Verify("Password123", SeedPasswordHash.ToLowerInvariant()));
        }

        /// <summary>
        /// Checks Verify: with empty or missing hash, returns false.
        /// </summary>
        [TestMethod]
        public void Verify_WithEmptyOrMissingHash_ReturnsFalse()
        {
            Assert.IsFalse(PasswordHasher.Verify("Password123", string.Empty));
            Assert.IsFalse(PasswordHasher.Verify("Password123", null));
        }
    }
}
