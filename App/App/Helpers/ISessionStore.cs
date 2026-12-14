namespace App.Helpers
{
    public interface ISessionStore
    {
        void Save(string token);
        string Load();
        void Clear();
    }
}
