using SoC.GoodExample.Models;

namespace SoC.GoodExample.Validation
{
    // ✅ GOOD: Separate validator for users
    public class UserValidator
    {
        public ValidationResult Validate(string username, string email, string password)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(username) || username.Length < 3)
                errors.Add("Username must be at least 3 characters");

            if (string.IsNullOrWhiteSpace(email) || !IsValidEmail(email))
                errors.Add("Invalid email address");

            if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
                errors.Add("Password must be at least 8 characters");

            return new ValidationResult
            {
                IsValid = errors.Count == 0,
                Errors = errors
            };
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}
