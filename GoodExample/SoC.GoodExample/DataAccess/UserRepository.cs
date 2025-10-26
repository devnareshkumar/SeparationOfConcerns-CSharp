using System.Data.SqlClient;
using SoC.GoodExample.Models;

namespace SoC.GoodExample.DataAccess
{
    // ✅ GOOD: Only handles user data persistence
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;

        public UserRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void Add(User user)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(
                    @"INSERT INTO Users (Username, Email, Password, FullName, CreatedDate, IsActive) 
                      VALUES (@user, @email, @pass, @name, @date, @active)",
                    conn);

                cmd.Parameters.AddWithValue("@user", user.Username);
                cmd.Parameters.AddWithValue("@email", user.Email);
                cmd.Parameters.AddWithValue("@pass", user.Password);
                cmd.Parameters.AddWithValue("@name", user.FullName);
                cmd.Parameters.AddWithValue("@date", user.CreatedDate);
                cmd.Parameters.AddWithValue("@active", user.IsActive);

                cmd.ExecuteNonQuery();
            }
        }

        public User GetByUsername(string username)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT * FROM Users WHERE Username = @user", conn);
                cmd.Parameters.AddWithValue("@user", username);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapUser(reader);
                    }
                }
            }
            return null;
        }

        public User GetByEmail(string email)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT * FROM Users WHERE Email = @email", conn);
                cmd.Parameters.AddWithValue("@email", email);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapUser(reader);
                    }
                }
            }
            return null;
        }

        public bool Exists(string username, string email)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Users WHERE Username = @user OR Email = @email", 
                    conn);
                cmd.Parameters.AddWithValue("@user", username);
                cmd.Parameters.AddWithValue("@email", email);

                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        private User MapUser(SqlDataReader reader)
        {
            return new User
            {
                Id = (int)reader["Id"],
                Username = reader["Username"].ToString(),
                Email = reader["Email"].ToString(),
                Password = reader["Password"].ToString(),
                FullName = reader["FullName"].ToString(),
                CreatedDate = (DateTime)reader["CreatedDate"],
                IsActive = (bool)reader["IsActive"]
            };
        }
    }
}
