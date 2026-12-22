using System;
using System.Security.Cryptography;
using LibraryManagementSystem.Helpers;
using System.Text;

namespace LibraryManagementSystem.Data
{
    /// <summary>
    /// New accounts use salted PBKDF2 with SHA-256. Old course databases
    /// keep working until an Admin chooses new passwords.
    /// </summary>
    public static class PasswordHasher
    {
        private const int ITERATIONS = 600000;
        private static readonly string Prefix = "pbkdf2-sha256$" +
            ITERATIONS.ToString(System.Globalization.CultureInfo.InvariantCulture) + "$";

        public static void ValidateTeam(string[] names, string[] passwords, bool allowUnchanged)
        {
            if (names == null || passwords == null || names.Length != 4 || passwords.Length != 4)
                throw new LibraryRuleException("Provide one administrator and three librarians.");

            int changes = 0;
            for (int i = 0; i < names.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(names[i]) || names[i].Length > 32 ||
                    names[i].Trim() != names[i] || names[i].Equals("admin", StringComparison.OrdinalIgnoreCase) ||
                    names[i].Equals("librarian", StringComparison.OrdinalIgnoreCase))
                    throw new LibraryRuleException("Choose a personal username of up to 32 characters for each row.");
                foreach (char c in names[i])
                    if (!(c >= 'a' && c <= 'z' || c >= 'A' && c <= 'Z' || c == '-' || c == '.' || c == '_'))
                        throw new LibraryRuleException("Use only letters A to Z, dots, hyphens or underscores in usernames.");

                for (int j = 0; j < i; j++)
                    if (names[i].Equals(names[j], StringComparison.OrdinalIgnoreCase))
                        throw new LibraryRuleException("Each person needs a different username.");

                if (allowUnchanged && string.IsNullOrEmpty(passwords[i])) continue;
                string value = passwords[i];
                // The local classroom also accepts ten digits. Keep leading zeros as entered.
                bool classroomNumber = value != null && value.Length == 10 && Validation.IsDigitsOnly(value);
                if (!classroomNumber && (string.IsNullOrWhiteSpace(value) || value.Length < 12 || value.Length > 128))
                    throw new LibraryRuleException("Use exactly 10 digits or a password of 12 to 128 characters.");
                for (int j = 0; j < i; j++)
                    if (passwords[i] == passwords[j])
                        throw new LibraryRuleException("Give each person a different password.");
                changes++;
            }
            if (changes == 0) throw new LibraryRuleException("Enter a new password for at least one person.");
        }

        internal static string[] HashTeam(string[] passwords)
        {
            string[] hashes = new string[passwords.Length];
            for (int i = 0; i < passwords.Length; i++)
                if (!string.IsNullOrEmpty(passwords[i])) hashes[i] = Hash(passwords[i]);
            return hashes;
        }

        public static string Hash(string password)
        {
            byte[] salt = new byte[16];
            using (RandomNumberGenerator random = RandomNumberGenerator.Create())
            {
                random.GetBytes(salt);
            }
            return Prefix + Convert.ToBase64String(salt) + "$" + Derive(password, salt);
        }

        private static string Derive(string password, byte[] salt)
        {
            using (Rfc2898DeriveBytes key = new Rfc2898DeriveBytes(password, salt, ITERATIONS, HashAlgorithmName.SHA256))
            {
                return Convert.ToBase64String(key.GetBytes(32));
            }
        }

        public static bool Verify(string password, string stored)
        {
            if (string.IsNullOrEmpty(password) || password.Length > 128 || string.IsNullOrEmpty(stored))
            {
                return false;
            }
            if (stored.Length == 64)
            {
                return Matches(LegacyHash(password), stored);
            }
            if (!stored.StartsWith(Prefix, StringComparison.Ordinal) || stored.Length != Prefix.Length + 24 + 1 + 44)
            {
                return false;
            }
            string[] parts = stored.Substring(Prefix.Length).Split('$');
            if (parts.Length != 2)
            {
                return false;
            }
            try
            {
                byte[] salt = Convert.FromBase64String(parts[0]);
                return salt.Length == 16 && Matches(Derive(password, salt), parts[1]);
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private static bool Matches(string expected, string stored)
        {
            if (expected.Length != stored.Length)
            {
                return false;
            }
            int difference = 0;
            for (int i = 0; i < expected.Length; i++)
            {
                difference |= expected[i] ^ stored[i];
            }
            return difference == 0;
        }

        private static string LegacyHash(string password)
        {
            using (SHA256 algorithm = SHA256.Create())
            {
                byte[] hashBytes = algorithm.ComputeHash(Encoding.UTF8.GetBytes(password));

                // Convert the bytes to lowercase hex so the hash is 64 readable characters.
                StringBuilder text = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    text.Append(hashBytes[i].ToString("x2"));
                }
                return text.ToString();
            }
        }
    }
}
