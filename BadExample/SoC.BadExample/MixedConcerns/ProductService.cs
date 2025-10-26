using System.Data.SqlClient;
using SoC.BadExample.Models;

namespace SoC.BadExample.MixedConcerns
{
    // ❌ BAD: UI formatting + Business logic + Data access all mixed
    public class ProductService
    {
        private readonly string _connectionString = "Server=localhost;Database=ProductDB;Trusted_Connection=true;";

        public string DisplayProductCatalog()
        {
            // ❌ Data access + UI formatting in same method
            var result = new System.Text.StringBuilder();
            result.AppendLine("=== PRODUCT CATALOG ===\n");

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT * FROM Products WHERE IsAvailable = 1", conn);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        // ❌ UI formatting logic mixed with data reading
                        result.AppendLine($"[{reader["Id"]}] {reader["Name"]}");
                        result.AppendLine($"    Price: ${reader["Price"]}");
                        result.AppendLine($"    Stock: {reader["StockQuantity"]} units");
                        result.AppendLine($"    {reader["Description"]}\n");
                    }
                }
            }

            return result.ToString();
        }

        public string UpdateProductPrice(int productId, decimal newPrice)
        {
            // ❌ Validation + Business logic + Data access mixed
            if (newPrice <= 0)
                return "ERROR: Price must be positive!";

            // Business rule: No price increase > 50%
            decimal currentPrice = 0;
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var selectCmd = new SqlCommand("SELECT Price FROM Products WHERE Id = @id", conn);
                selectCmd.Parameters.AddWithValue("@id", productId);
                currentPrice = (decimal)selectCmd.ExecuteScalar();
            }

            if (newPrice > currentPrice * 1.5m)
                return "ERROR: Price increase cannot exceed 50%!";

            // Update database
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var updateCmd = new SqlCommand("UPDATE Products SET Price = @price WHERE Id = @id", conn);
                updateCmd.Parameters.AddWithValue("@price", newPrice);
                updateCmd.Parameters.AddWithValue("@id", productId);
                updateCmd.ExecuteNonQuery();
            }

            return $"SUCCESS: Product price updated to ${newPrice}";
        }
    }
}
