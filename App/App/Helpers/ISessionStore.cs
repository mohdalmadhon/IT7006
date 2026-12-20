namespace App.Helpers
{
    /// <summary>
    /// Saves the session token on this computer so the user stays signed in.
    /// </summary>
    public interface ISessionStore
    {
        /// <summary>
        /// Saves the token.
        /// </summary>
        void Save(string token);
        /// <summary>
        /// Returns the saved token, or null.
        /// </summary>
        string Load();
        /// <summary>
        /// Deletes the saved token.
        /// </summary>
        void Clear();
    }
}
