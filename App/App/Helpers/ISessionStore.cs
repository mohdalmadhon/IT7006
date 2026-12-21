namespace App.Helpers
{
    // Saves the session token on this computer so the user stays signed in
    public interface ISessionStore
    {
        void Save(string token);
        string Load();
        void Clear();
    }
}
