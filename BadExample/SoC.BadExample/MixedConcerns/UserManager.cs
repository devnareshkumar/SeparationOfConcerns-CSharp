using System.Data.SqlClient;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using SoC.BadExample.Models;

namespace SoC.BadExample.MixedConcerns
{
    // ❌ BAD: Everything mixed in one class!
    public class UserManager
    {
        private readonly string _dbConnection = "Server=localhost;Database=UserDB;Trusted_Connection=true;";

        public string RegisterUser(string username, string email, string password, string fullName)
        {
            // ❌ Validation + Business Logic + Data Access + Email all mixed!

            // Validation
            if (string.IsNullOrWhiteSpace(username) || username.Length < 3)
                return "Username must be at least 3 characters!";

            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
                return "Invalid email address!";

            if (password.Length < 8)
                return "Password must be at least 8 characters!";

            // Check if user exists (data access in validation!)
            using (var conn = new SqlConnection(_dbConnection))
            {
                conn.Open();
                var checkCmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Username = @user OR Email = @email", conn);
                checkCmd.Parameters.AddWithValue("@user", username);
                checkCmd.Parameters.AddWithValue("@email", email);

                int count = (int)checkCmd.ExecuteScalar();
                if (count > 0)
                    return "User already exists!";
            }

            // Hash password (business logic)
            string hashedPassword = HashPassword(password);

            // Save to database
            var user = new User
            {
                Username = username,
                Email = email,
                Password = hashedPassword,
                FullName = fullName,
                CreatedDate = DateTime.Now,
                IsActive = true
            };

            try
            {
                using (var conn = new SqlConnection(_dbConnection))
                {
                    conn.Open();
                    var insertCmd = new SqlCommand(
                        "INSERT INTO Users (Username, Email, Password, FullName, CreatedDate, IsActive) VALUES (@user, @email, @pass, @name, @date, @active)",
                        conn);

                    insertCmd.Parameters.AddWithValue("@user", user.Username);
                    insertCmd.Parameters.AddWithValue("@email", user.Email);
                    insertCmd.Parameters.AddWithValue("@pass", user.Password);
                    insertCmd.Parameters.AddWithValue("@name", user.FullName);
                    insertCmd.Parameters.AddWithValue("@date", user.CreatedDate);
                    insertCmd.Parameters.AddWithValue("@active", user.IsActive);

                    insertCmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                return $"Failed to create user: {ex.Message}";
            }

            // Send welcome email
            SendWelcomeEmail(email, fullName);

            return $"User {username} created successfully! Welcome email sent.";
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(bytes);
            }
        }

        private void SendWelcomeEmail(string email, string name)
        {
            // Email logic mixed in user management
            try
            {
                var smtp = new SmtpClient("smtp.company.com", 587);
                var msg = new MailMessage("noreply@company.com", email, 
                    "Welcome!", 
                    $"Hello {name}, welcome to our platform!");
                smtp.Send(msg);
            }
            catch
            {
                // Silently fail
            }
        }
    }
}
