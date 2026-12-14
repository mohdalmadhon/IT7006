namespace App.Helpers
{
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
