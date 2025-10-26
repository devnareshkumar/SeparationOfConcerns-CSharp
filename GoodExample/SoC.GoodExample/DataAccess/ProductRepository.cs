using System.Data.SqlClient;

namespace SoC.GoodExample.DataAccess
{
    public class ProductRepository : IProductRepository
    {
        private readonly string _connectionString;

        public ProductRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public bool HasSufficientStock(int productId, int quantity)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT StockQuantity FROM Products WHERE Id = @id", conn);
                cmd.Parameters.AddWithValue("@id", productId);

                var currentStock = (int)cmd.ExecuteScalar();
                return currentStock >= quantity;
            }
        }

        public void UpdateStock(int productId, int quantityChange)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "UPDATE Products SET StockQuantity = StockQuantity + @change WHERE Id = @id", 
                    conn);
                cmd.Parameters.AddWithValue("@change", quantityChange);
                cmd.Parameters.AddWithValue("@id", productId);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
