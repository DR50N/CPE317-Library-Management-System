using System.Text.RegularExpressions;

namespace LibraryManagementSystem.Helpers
{
    /// <summary>
    /// The checks the forms run on what the user typed, before anything is
    /// sent to the database.
    /// </summary>
    public static class Validation
    {
        // Classroom format check. The domain needs at least two non-empty labels.
        private static readonly Regex EmailPattern =
            new Regex(@"^[^\s@.,;<>]+(?:\.[^\s@.,;<>]+)*@(?:[A-Za-z0-9](?:[A-Za-z0-9-]{0,61}[A-Za-z0-9])?\.)+[A-Za-z]{2,63}\z");

        private const int PHONE_MIN_DIGITS = 10;
        private const int PHONE_MAX_DIGITS = 15;

        /// <summary>True when the text is not null, empty or only spaces.</summary>
        public static bool IsFilled(string text)
        {
            return !string.IsNullOrWhiteSpace(text);
        }

        public static bool IsValidEmail(string email)
        {
            if (!IsFilled(email))
            {
                return false;
            }
            string value = email.Trim();
            return value.Length <= 150 && value.IndexOf('@') <= 64 && EmailPattern.IsMatch(value);
        }

        /// <summary>
        /// Only the characters 0-9. char.IsDigit would also accept digits
        /// from other alphabets, which is not what a phone number needs.
        /// </summary>
        public static bool IsDigitsOnly(string text)
        {
            if (!IsFilled(text))
            {
                return false;
            }

            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] < '0' || text[i] > '9')
                {
                    return false;
                }
            }
            return true;
        }

        public static bool IsValidPhone(string phone)
        {
            if (!IsDigitsOnly(phone))
            {
                return false;
            }

            int length = phone.Length;
            return length >= PHONE_MIN_DIGITS && length <= PHONE_MAX_DIGITS;
        }
    }
}
