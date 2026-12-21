namespace App.Helpers
{
    // Saves the session token in a file in the user's local application data folder
    public class FileSessionStore : ISessionStore
    {
        public void Save(string token)
        {
            SessionStore.Save(token);
        }

        public string Load()
        {
            return SessionStore.Load();
        }

        public void Clear()
        {
            SessionStore.Clear();
        }
    }
}
