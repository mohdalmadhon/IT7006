namespace App.Helpers
{
    /// <summary>
    /// Saves the session token in a file in the user's local application data folder.
    /// </summary>
    public class FileSessionStore : ISessionStore
    {
        /// <summary>
        /// Saves the token.
        /// </summary>
        public void Save(string token)
        {
            SessionStore.Save(token);
        }

        /// <summary>
        /// Returns the saved token, or null.
        /// </summary>
        public string Load()
        {
            return SessionStore.Load();
        }

        /// <summary>
        /// Deletes the saved token.
        /// </summary>
        public void Clear()
        {
            SessionStore.Clear();
        }
    }
}
