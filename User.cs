using System;
using System.Security.Cryptography;
using System.Text;

namespace WeAreCars.Models
{
    public sealed class User
    {
        public string Username { get; }
        public string PasswordHash { get; }
        public byte[] Salt { get; }

        public User(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username cannot be empty", nameof(username));

            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password cannot be empty", nameof(password));

            Username = username.Trim();
            Salt = GenerateSalt();
            PasswordHash = HashPassword(password, Salt);
        }

        public bool ValidateLogin(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return false;

            var inputHash = HashPassword(password, Salt);
            return Username.Equals(username.Trim(), StringComparison.OrdinalIgnoreCase)
                   && SecureEquals(PasswordHash, inputHash);
        }

        private static byte[] GenerateSalt()
        {
            using (var rng = new RNGCryptoServiceProvider())
            {
                var salt = new byte[16];
                rng.GetBytes(salt);
                return salt;
            }
        }

        private static string HashPassword(string password, byte[] salt)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000))
            {
                byte[] hash = pbkdf2.GetBytes(20); // 20-byte hash
                return Convert.ToBase64String(hash);
            }
        }

        private static bool SecureEquals(string a, string b)
        {
            if (a.Length != b.Length) return false;

            int result = 0;
            for (int i = 0; i < a.Length; i++)
            {
                result |= a[i] ^ b[i];
            }
            return result == 0;
        }
    }
}