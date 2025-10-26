using SoC.GoodExample.Models;

namespace SoC.GoodExample.DataAccess
{
    public interface IUserRepository
    {
        void Add(User user);
        User GetByUsername(string username);
        User GetByEmail(string email);
        bool Exists(string username, string email);
    }
}
