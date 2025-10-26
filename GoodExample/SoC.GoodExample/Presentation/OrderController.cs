using SoC.GoodExample.Models;
using SoC.GoodExample.BusinessLogic;

namespace SoC.GoodExample.Presentation
{
    // ✅ GOOD: Controller is THIN - only handles routing and coordination
    // No business logic, no data access, no validation
    public class OrderController
    {
        private readonly OrderService _orderService;

        public OrderController(OrderService orderService)
        {
            _orderService = orderService;
        }

        public string CreateOrder(Order order)
        {
            // Simply delegate to service
            var result = _orderService.ProcessOrder(order);

            if (result.IsSuccess)
            {
                return $"SUCCESS: Order #{result.OrderId} created! Total: ${result.TotalAmount}";
            }
            else
            {
                return $"ERROR: {result.ErrorMessage}";
            }
        }

        public string GetOrderDetails(int orderId)
        {
            var order = _orderService.GetOrderDetails(orderId);

            if (order != null)
            {
                return $"Order #{order.Id} for {order.CustomerName} - ${order.TotalAmount} ({order.Status})";
            }
            else
            {
                return "Order not found";
            }
        }
    }
}
