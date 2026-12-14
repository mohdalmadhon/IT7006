using System.Text.RegularExpressions;

namespace App.Helpers
{
    public static class InputValidator
    {
        private static readonly Regex EmailPattern =
            new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

        public static bool IsEmpty(string value)
        {
            return string.IsNullOrWhiteSpace(value);
        }

        public static bool IsValidEmail(string value)
        {
            return !IsEmpty(value) && EmailPattern.IsMatch(value.Trim());
        }
    }
}
