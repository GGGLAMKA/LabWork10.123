using System.Text.RegularExpressions;

namespace LabWork10
{
    public static class PasswordValidator
    {
        public static bool ValidatePassword(string? password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 8)
                return false;

            bool hasDigit = Regex.IsMatch(password, @"\d");
            bool hasLatinLetter = Regex.IsMatch(password, @"[a-zA-Z]");

            return hasDigit && hasLatinLetter;
        }
    }       
}
