using SoC.GoodExample.Models;
using SoC.GoodExample.Presentation;
using SoC.GoodExample.BusinessLogic;
using SoC.GoodExample.DataAccess;
using SoC.GoodExample.Validation;
using SoC.GoodExample.Infrastructure;

namespace SoC.GoodExample
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== GOOD EXAMPLE: Proper Separation of Concerns ===\n");

            // ✅ Setup dependencies (in real app, use DI container)
            var connectionString = "Server=localhost;Database=OrderDB;Trusted_Connection=true;";

            var orderRepository = new OrderRepository(connectionString);
            var productRepository = new ProductRepository(connectionString);
            var orderValidator = new OrderValidator();
            var emailService = new EmailService("smtp.company.com", 587, "orders@company.com");

            var orderService = new OrderService(
                orderRepository, 
                orderValidator, 
                emailService, 
                productRepository);

            var orderController = new OrderController(orderService);

            // Create order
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

            var result = orderController.CreateOrder(order);
            Console.WriteLine(result);

            Console.WriteLine("\n=== BENEFITS OF THIS APPROACH ===");
            Console.WriteLine("✅ Can test each layer independently");
            Console.WriteLine("✅ Business logic is reusable");
            Console.WriteLine("✅ Easy to mock dependencies for testing");
            Console.WriteLine("✅ Can change database without touching business logic");
            Console.WriteLine("✅ Clear separation of responsibilities");
            Console.WriteLine("✅ Follows Single Responsibility Principle");
            Console.WriteLine("✅ Low coupling, high cohesion");
            Console.WriteLine("✅ Easy to maintain and extend");

            Console.WriteLine("\n=== ARCHITECTURE ===");
            Console.WriteLine("Presentation (Controller) → Business Logic (Service)");
            Console.WriteLine("                          ↓");
            Console.WriteLine("                    Validation");
            Console.WriteLine("                          ↓");
            Console.WriteLine("                  Data Access (Repository)");
            Console.WriteLine("                          ↓");
            Console.WriteLine("                  Infrastructure (Email)");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
