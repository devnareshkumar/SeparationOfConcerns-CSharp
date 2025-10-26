using System.Data.SqlClient;
using System.Net.Mail;
using System.Text;
using SoC.BadExample.Models;

namespace SoC.BadExample.MixedConcerns
{
    // ❌ BAD: This class violates Separation of Concerns!
    // It handles: Validation, Business Logic, Data Access, Email, and Presentation
    public class OrderController
    {
        private readonly string _connectionString = "Server=localhost;Database=OrderDB;Trusted_Connection=true;";

        public string ProcessNewOrder(Order order)
        {
            // ❌ CONCERN 1: VALIDATION (should be in Validator)
            if (string.IsNullOrWhiteSpace(order.CustomerName))
            {
                return "ERROR: Customer name is required!"; // ❌ UI message in controller
            }

            if (string.IsNullOrWhiteSpace(order.CustomerEmail) || !order.CustomerEmail.Contains("@"))
            {
                return "ERROR: Valid email is required!";
            }

            if (order.Items == null || order.Items.Count == 0)
            {
                return "ERROR: Order must have at least one item!";
            }

            // ❌ CONCERN 2: BUSINESS LOGIC (should be in Service)
            decimal totalAmount = 0;
            foreach (var item in order.Items)
            {
                if (item.Quantity <= 0)
                {
                    return "ERROR: Quantity must be greater than zero!";
                }

                // Calculate pricing with business rules
                if (item.Quantity >= 10)
                {
                    // 10% bulk discount
                    totalAmount += item.Quantity * item.UnitPrice * 0.9m;
                }
                else
                {
                    totalAmount += item.Quantity * item.UnitPrice;
                }
            }

            // Apply shipping charges based on total
            if (totalAmount < 100)
            {
                totalAmount += 15; // Shipping fee
            }

            order.TotalAmount = totalAmount;
            order.OrderDate = DateTime.Now;
            order.Status = "Pending";

            // ❌ CONCERN 3: DATA ACCESS (should be in Repository)
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    // Insert order
                    var cmdText = @"INSERT INTO Orders (CustomerName, CustomerEmail, TotalAmount, OrderDate, Status) 
                                   VALUES (@name, @email, @total, @date, @status); 
                                   SELECT SCOPE_IDENTITY();";

                    using (var command = new SqlCommand(cmdText, connection))
                    {
                        command.Parameters.AddWithValue("@name", order.CustomerName);
                        command.Parameters.AddWithValue("@email", order.CustomerEmail);
                        command.Parameters.AddWithValue("@total", order.TotalAmount);
                        command.Parameters.AddWithValue("@date", order.OrderDate);
                        command.Parameters.AddWithValue("@status", order.Status);

                        order.Id = Convert.ToInt32(command.ExecuteScalar());
                    }

                    // Insert order items
                    foreach (var item in order.Items)
                    {
                        var itemCmdText = @"INSERT INTO OrderItems (OrderId, ProductId, ProductName, Quantity, UnitPrice, Subtotal) 
                                          VALUES (@orderId, @prodId, @prodName, @qty, @price, @subtotal)";

                        using (var itemCommand = new SqlCommand(itemCmdText, connection))
                        {
                            itemCommand.Parameters.AddWithValue("@orderId", order.Id);
                            itemCommand.Parameters.AddWithValue("@prodId", item.ProductId);
                            itemCommand.Parameters.AddWithValue("@prodName", item.ProductName);
                            itemCommand.Parameters.AddWithValue("@qty", item.Quantity);
                            itemCommand.Parameters.AddWithValue("@price", item.UnitPrice);
                            itemCommand.Parameters.AddWithValue("@subtotal", item.Subtotal);

                            itemCommand.ExecuteNonQuery();
                        }
                    }

                    // Update product stock
                    foreach (var item in order.Items)
                    {
                        var stockCmdText = "UPDATE Products SET StockQuantity = StockQuantity - @qty WHERE Id = @id";
                        using (var stockCommand = new SqlCommand(stockCmdText, connection))
                        {
                            stockCommand.Parameters.AddWithValue("@qty", item.Quantity);
                            stockCommand.Parameters.AddWithValue("@id", item.ProductId);
                            stockCommand.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return $"ERROR: Failed to save order - {ex.Message}";
            }

            // ❌ CONCERN 4: EMAIL/NOTIFICATION (should be in EmailService)
            try
            {
                var emailBody = new StringBuilder();
                emailBody.AppendLine($"Dear {order.CustomerName},");
                emailBody.AppendLine($"\nYour order #{order.Id} has been received!");
                emailBody.AppendLine($"\nOrder Details:");

                foreach (var item in order.Items)
                {
                    emailBody.AppendLine($"- {item.ProductName}: {item.Quantity} x ${item.UnitPrice} = ${item.Subtotal}");
                }

                emailBody.AppendLine($"\nTotal Amount: ${order.TotalAmount}");
                emailBody.AppendLine($"\nThank you for your order!");

                var smtpClient = new SmtpClient("smtp.company.com", 587)
                {
                    Credentials = new System.Net.NetworkCredential("orders@company.com", "password123"),
                    EnableSsl = true
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress("orders@company.com"),
                    Subject = $"Order Confirmation #{order.Id}",
                    Body = emailBody.ToString(),
                    IsBodyHtml = false
                };

                mailMessage.To.Add(order.CustomerEmail);

                smtpClient.Send(mailMessage);
            }
            catch (Exception ex)
            {
                // Email failed but order was saved - what now?
                Console.WriteLine($"Warning: Email failed - {ex.Message}");
            }

            // ❌ CONCERN 5: PRESENTATION/UI (should be in View/Response)
            return $"SUCCESS: Order #{order.Id} created! Total: ${order.TotalAmount}. Confirmation email sent to {order.CustomerEmail}";
        }

        // Another method with mixed concerns
        public string GetOrderDetails(int orderId)
        {
            // ❌ Data Access mixed with Presentation
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    var cmdText = "SELECT * FROM Orders WHERE Id = @id";

                    using (var command = new SqlCommand(cmdText, connection))
                    {
                        command.Parameters.AddWithValue("@id", orderId);

                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // ❌ Building UI string in data access code
                                return $"Order #{reader["Id"]} for {reader["CustomerName"]} - ${reader["TotalAmount"]} ({reader["Status"]})";
                            }
                        }
                    }
                }

                return "Order not found";
            }
            catch (Exception ex)
            {
                return $"ERROR: {ex.Message}";
            }
        }
    }

    // PROBLEMS WITH THIS APPROACH:
    // 1. Cannot test validation without database
    // 2. Cannot reuse business logic elsewhere
    // 3. Hard to mock email service for testing
    // 4. Changing database requires changing everything
    // 5. Business rules scattered with infrastructure code
    // 6. Violates Single Responsibility Principle
    // 7. High coupling, low cohesion
    // 8. Difficult to maintain and extend
}
