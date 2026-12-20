using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace App.Helpers
{
    /// <summary>
    /// Saves the session token on this computer using a file store.
    /// </summary>
    public static class SessionStore
    {
        private static readonly string FolderPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SCAIS");
        private static readonly string FilePath = Path.Combine(FolderPath, "session.dat");
        private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("SCAIS.Session.v1");

        /// <summary>
        /// Saves the token.
        /// </summary>
        public static void Save(string token)
        {
            Directory.CreateDirectory(FolderPath);
            byte[] encrypted = ProtectedData.Protect(Encoding.UTF8.GetBytes(token), Entropy, DataProtectionScope.CurrentUser);
            File.WriteAllBytes(FilePath, encrypted);
        }

        /// <summary>
        /// Returns the saved token, or null.
        /// </summary>
        public static string Load()
        {
            if (!File.Exists(FilePath))
            {
                return null;
            }
            try
            {
                byte[] decrypted = ProtectedData.Unprotect(File.ReadAllBytes(FilePath), Entropy, DataProtectionScope.CurrentUser);
                return Encoding.UTF8.GetString(decrypted);
            }
            catch (CryptographicException)
            {
                Clear();
                return null;
            }
            catch (IOException)
            {
                return null;
            }
        }

        /// <summary>
        /// Deletes the saved token.
        /// </summary>
        public static void Clear()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    File.Delete(FilePath);
                }
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }
    }
}
