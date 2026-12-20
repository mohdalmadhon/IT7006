using App.Helpers;

namespace App.Tests.Fakes
{
    /// <summary>
    /// In-memory session store used by the login tests.
    /// </summary>
    public class FakeSessionStore : ISessionStore
    {
        public string Token { get; set; }

        /// <summary>
        /// Saves the token in memory.
        /// </summary>
        public void Save(string token)
        {
            Token = token;
        }

        /// <summary>
        /// Returns the token saved in memory.
        /// </summary>
        public string Load()
        {
            return Token;
        }

        /// <summary>
        /// Clears the token saved in memory.
        /// </summary>
        public void Clear()
        {
            Token = null;
        }
    }
}
