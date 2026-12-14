using App.Helpers;

namespace App.Tests.Fakes
{
    public class FakeSessionStore : ISessionStore
    {
        public string Token { get; set; }

        public void Save(string token)
        {
            Token = token;
        }

        public string Load()
        {
            return Token;
        }

        public void Clear()
        {
            Token = null;
        }
    }
}
