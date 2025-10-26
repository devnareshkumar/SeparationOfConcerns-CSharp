using SoC.BadExample.MixedConcerns;
using SoC.BadExample.Models;

namespace SoC.BadExample
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== BAD EXAMPLE: Mixed Concerns ===\n");

            // ❌ All logic mixed in controller
            var orderController = new OrderController();

            var order = new Order
            {
                CustomerName = "John Doe",
                CustomerEmail = "john@example.com",
                Items = new List<OrderItem>
                {
                    new OrderItem 
                    { 
                        ProductId = 1, 
                        ProductName = "Laptop", 
                        Quantity = 2, 
                        UnitPrice = 999.99m 
                    },
                    new OrderItem 
                    { 
                        ProductId = 2, 
                        ProductName = "Mouse", 
                        Quantity = 5, 
                        UnitPrice = 29.99m 
                    }
                }
            };

            var result = orderController.ProcessNewOrder(order);
            Console.WriteLine(result);

            Console.WriteLine("\n=== PROBLEMS WITH THIS APPROACH ===");
            Console.WriteLine("❌ Cannot test validation without database");
            Console.WriteLine("❌ Cannot reuse business logic elsewhere");
            Console.WriteLine("❌ Hard to mock email service for testing");
            Console.WriteLine("❌ Changing database requires changing everything");
            Console.WriteLine("❌ Business rules mixed with infrastructure code");
            Console.WriteLine("❌ Violates Single Responsibility Principle");
            Console.WriteLine("❌ High coupling, low cohesion");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
