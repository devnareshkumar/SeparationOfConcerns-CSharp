using System.Security.Cryptography;
using System.Text;
using SoC.GoodExample.Models;
using SoC.GoodExample.DataAccess;
using SoC.GoodExample.Validation;
using SoC.GoodExample.Infrastructure;

namespace SoC.GoodExample.BusinessLogic
{
    // ✅ GOOD: Service handles user business logic only
    public class UserService
    {
        private readonly IUserRepository _userRepository;
        private readonly UserValidator _validator;
        private readonly IEmailService _emailService;

        public UserService(
            IUserRepository userRepository,
            UserValidator validator,
            IEmailService emailService)
        {
            _userRepository = userRepository;
            _validator = validator;
            _emailService = emailService;
        }

        public UserRegistrationResult RegisterUser(string username, string email, string password, string fullName)
        {
            // 1. Validate input
            var validationResult = _validator.Validate(username, email, password);
            if (!validationResult.IsValid)
            {
                return UserRegistrationResult.Failed(validationResult.GetErrorMessage());
            }

            // 2. Check if user already exists
            if (_userRepository.Exists(username, email))
            {
                return UserRegistrationResult.Failed("User already exists");
            }

            // 3. Apply business logic (hash password)
            var hashedPassword = HashPassword(password);

            // 4. Create user entity
            var user = new User
            {
                Username = username,
                Email = email,
                Password = hashedPassword,
                FullName = fullName,
                CreatedDate = DateTime.Now,
                IsActive = true
            };

            // 5. Save to database
            _userRepository.Add(user);

            // 6. Send welcome email
            _emailService.SendWelcomeEmail(email, fullName);

            return UserRegistrationResult.Success(username);
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(bytes);
            }
        }
    }

    public class UserRegistrationResult
    {
        public bool IsSuccess { get; set; }
        public string Username { get; set; }
        public string ErrorMessage { get; set; }

        public static UserRegistrationResult Success(string username)
        {
            return new UserRegistrationResult { IsSuccess = true, Username = username };
        }

        public static UserRegistrationResult Failed(string error)
        {
            return new UserRegistrationResult { IsSuccess = false, ErrorMessage = error };
        }
    }
}
