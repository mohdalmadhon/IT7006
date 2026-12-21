using App.Helpers;

namespace App.Tests.Fakes
{
    // In-memory session store used by the login tests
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
