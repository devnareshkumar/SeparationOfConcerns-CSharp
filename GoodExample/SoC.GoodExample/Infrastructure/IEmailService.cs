using SoC.GoodExample.Models;

namespace SoC.GoodExample.Infrastructure
{
    // ✅ GOOD: Interface for cross-cutting email concern
    public interface IEmailService
    {
        void SendOrderConfirmation(Order order);
        void SendWelcomeEmail(string email, string fullName);
    }
}
