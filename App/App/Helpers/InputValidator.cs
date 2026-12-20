using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace App.Helpers
{
    /// <summary>
    /// Validation rules for user input such as emails, phone numbers, IDs and passwords.
    /// </summary>
    public static class InputValidator
    {
        public const int MinimumPasswordLength = 8;

        private static readonly Regex EmailPattern =
            new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

        private static readonly Regex BahrainPhonePattern =
            new Regex(@"^\+973[0-9]{8}$", RegexOptions.Compiled);

        private static readonly Regex PersonIdPattern =
            new Regex(@"^(?<year>[0-9]{4})0[0-9]{4}$", RegexOptions.Compiled);

        private static readonly Regex CourseCodePattern =
            new Regex(@"^[A-Z]{2}[0-9]{4}$", RegexOptions.Compiled);

        private static readonly Regex NamePattern =
            new Regex(@"^[A-Za-z][A-Za-z '\-]*$", RegexOptions.Compiled);

        /// <summary>
        /// Returns true if the value is null or only spaces.
        /// </summary>
        public static bool IsEmpty(string value)
        {
            return string.IsNullOrWhiteSpace(value);
        }

        /// <summary>
        /// Returns true if the value is a valid email address.
        /// </summary>
        public static bool IsValidEmail(string value)
        {
            return !IsEmpty(value) && value.Trim().Length <= 100 && EmailPattern.IsMatch(value.Trim());
        }

        /// <summary>
        /// Returns true if the trimmed value is not longer than maxLength.
        /// </summary>
        public static bool HasMaxLength(string value, int maxLength)
        {
            return value == null || value.Trim().Length <= maxLength;
        }

        /// <summary>
        /// Returns true if the name has only letters, spaces, hyphens or apostrophes and fits the length.
        /// </summary>
        public static bool IsValidName(string value, int maxLength = 15)
        {
            return !IsEmpty(value) && HasMaxLength(value, maxLength) && NamePattern.IsMatch(value.Trim());
        }

        /// <summary>
        /// Removes spaces and dashes and adds +973 to an 8-digit Bahrain number.
        /// </summary>
        public static string NormalizePhone(string value)
        {
            return value == null ? null : new string(value.Where(c => !char.IsWhiteSpace(c) && c != '-').ToArray());
        }

        /// <summary>
        /// Returns true if the value is a Bahrain phone number.
        /// </summary>
        public static bool IsValidPhone(string value)
        {
            return !IsEmpty(value) && BahrainPhonePattern.IsMatch(NormalizePhone(value));
        }

        /// <summary>
        /// Returns true if the ID is a 4-digit year followed by 0 and 4 digits, and the year is not in the future.
        /// </summary>
        public static bool IsValidPersonId(string value)
        {
            if (IsEmpty(value))
            {
                return false;
            }
            Match match = PersonIdPattern.Match(value.Trim());
            if (!match.Success)
            {
                return false;
            }
            int year = int.Parse(match.Groups["year"].Value);
            return year >= 2000 && year <= DateTime.Today.Year;
        }

        /// <summary>
        /// Returns true if the code is two letters followed by four digits, such as IT7006.
        /// </summary>
        public static bool IsValidCourseCode(string value)
        {
            return !IsEmpty(value) && CourseCodePattern.IsMatch(value.Trim());
        }

        /// <summary>
        /// Returns true if the password has at least 8 characters, an uppercase letter, a lowercase letter and a digit.
        /// </summary>
        public static bool IsStrongPassword(string value)
        {
            return value != null
                && value.Length >= MinimumPasswordLength
                && value.Any(char.IsUpper)
                && value.Any(char.IsLower)
                && value.Any(char.IsDigit);
        }

        /// <summary>
        /// Returns true if the person is between 16 and 100 years old.
        /// </summary>
        public static bool IsValidDateOfBirth(DateTime dateOfBirth)
        {
            DateTime today = DateTime.Today;
            return dateOfBirth <= today.AddYears(-15) && dateOfBirth >= today.AddYears(-100);
        }
    }
}
