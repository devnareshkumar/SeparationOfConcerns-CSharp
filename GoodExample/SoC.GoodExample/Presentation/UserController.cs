using SoC.GoodExample.BusinessLogic;

namespace SoC.GoodExample.Presentation
{
    // ✅ GOOD: Thin controller - delegates to service
    public class UserController
    {
        private readonly UserService _userService;

        public UserController(UserService userService)
        {
            _userService = userService;
        }

        public string RegisterUser(string username, string email, string password, string fullName)
        {
            var result = _userService.RegisterUser(username, email, password, fullName);

            if (result.IsSuccess)
            {
                return $"SUCCESS: User {result.Username} registered successfully!";
            }
            else
            {
                return $"ERROR: {result.ErrorMessage}";
            }
        }
    }
}
