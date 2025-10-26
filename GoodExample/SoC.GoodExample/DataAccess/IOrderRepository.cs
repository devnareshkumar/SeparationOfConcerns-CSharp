using SoC.GoodExample.Models;

namespace SoC.GoodExample.DataAccess
{
    // ✅ GOOD: Interface for data access abstraction
    public interface IOrderRepository
    {
        int Save(Order order);
        Order GetById(int id);
        List<Order> GetAll();
        void UpdateStatus(int orderId, string status);
    }
}
