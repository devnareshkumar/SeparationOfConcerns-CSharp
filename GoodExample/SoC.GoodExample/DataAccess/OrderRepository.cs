using System.Data.SqlClient;
using SoC.GoodExample.Models;

namespace SoC.GoodExample.DataAccess
{
    // ✅ GOOD: Repository handles ONLY data access
    // Single Responsibility: Persist and retrieve orders
    public class OrderRepository : IOrderRepository
    {
        private readonly string _connectionString;

        public OrderRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public int Save(Order order)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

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
            }

            return order.Id;
        }

        public Order GetById(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var cmdText = "SELECT * FROM Orders WHERE Id = @id";

                using (var command = new SqlCommand(cmdText, connection))
                {
                    command.Parameters.AddWithValue("@id", id);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Order
                            {
                                Id = (int)reader["Id"],
                                CustomerName = reader["CustomerName"].ToString(),
                                CustomerEmail = reader["CustomerEmail"].ToString(),
                                TotalAmount = (decimal)reader["TotalAmount"],
                                OrderDate = (DateTime)reader["OrderDate"],
                                Status = reader["Status"].ToString()
                            };
                        }
                    }
                }
            }

            return null;
        }

        public List<Order> GetAll()
        {
            var orders = new List<Order>();

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var cmdText = "SELECT * FROM Orders";

                using (var command = new SqlCommand(cmdText, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        orders.Add(new Order
                        {
                            Id = (int)reader["Id"],
                            CustomerName = reader["CustomerName"].ToString(),
                            CustomerEmail = reader["CustomerEmail"].ToString(),
                            TotalAmount = (decimal)reader["TotalAmount"],
                            OrderDate = (DateTime)reader["OrderDate"],
                            Status = reader["Status"].ToString()
                        });
                    }
                }
            }

            return orders;
        }

        public void UpdateStatus(int orderId, string status)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var cmdText = "UPDATE Orders SET Status = @status WHERE Id = @id";

                using (var command = new SqlCommand(cmdText, connection))
                {
                    command.Parameters.AddWithValue("@status", status);
                    command.Parameters.AddWithValue("@id", orderId);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
