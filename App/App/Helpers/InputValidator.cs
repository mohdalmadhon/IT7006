using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace App.Helpers
{
    // Validation rules for user input such as emails, phone numbers, IDs and passwords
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

        public static bool IsEmpty(string value)
        {
            return string.IsNullOrWhiteSpace(value);
        }

        public static bool IsValidEmail(string value)
        {
            return !IsEmpty(value) && value.Trim().Length <= 100 && EmailPattern.IsMatch(value.Trim());
        }

        public static bool HasMaxLength(string value, int maxLength)
        {
            return value == null || value.Trim().Length <= maxLength;
        }

        public static bool IsValidName(string value, int maxLength = 15)
        {
            return !IsEmpty(value) && HasMaxLength(value, maxLength) && NamePattern.IsMatch(value.Trim());
        }

        public static string NormalizePhone(string value)
        {
            return value == null ? null : new string(value.Where(c => !char.IsWhiteSpace(c) && c != '-').ToArray());
        }

        public static bool IsValidPhone(string value)
        {
            return !IsEmpty(value) && BahrainPhonePattern.IsMatch(NormalizePhone(value));
        }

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

        public static bool IsValidCourseCode(string value)
        {
            return !IsEmpty(value) && CourseCodePattern.IsMatch(value.Trim());
        }

        public static bool IsStrongPassword(string value)
        {
            return value != null
                && value.Length >= MinimumPasswordLength
                && value.Any(char.IsUpper)
                && value.Any(char.IsLower)
                && value.Any(char.IsDigit);
        }

        public static bool IsValidDateOfBirth(DateTime dateOfBirth)
        {
            DateTime today = DateTime.Today;
            return dateOfBirth <= today.AddYears(-15) && dateOfBirth >= today.AddYears(-100);
        }
    }
}
