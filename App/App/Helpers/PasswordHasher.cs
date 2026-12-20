using System;
using System.Security.Cryptography;
using System.Text;

namespace App.Helpers
{
    /// <summary>
    /// Hashes passwords and session tokens with SHA-256.
    /// </summary>
    public static class PasswordHasher
    {
        /// <summary>
        /// Returns the SHA-256 hash of the value as 64 uppercase hex characters.
        /// </summary>
        public static string Hash(string value)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(value ?? string.Empty));
                StringBuilder builder = new StringBuilder(bytes.Length * 2);
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("X2"));
                }
                return builder.ToString();
            }
        }

        /// <summary>
        /// Returns true if the value matches the stored hash.
        /// </summary>
        public static bool Verify(string value, string hash)
        {
            if (string.IsNullOrEmpty(hash))
            {
                return false;
            }
            return string.Equals(Hash(value), hash, StringComparison.OrdinalIgnoreCase);
        }
    }
}
