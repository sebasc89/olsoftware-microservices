using System.Text.RegularExpressions;

namespace Shared.Common.Extensions
{
    public static class StringExtensions
    {
        public static bool IsValidEmail(this string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            var pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase);
        }

        public static string ToSnakeCase(this string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            var pattern = "([a-z0-9])([A-Z])";
            return Regex.Replace(text, pattern, "$1_$2").ToLower();
        }
    }
}
