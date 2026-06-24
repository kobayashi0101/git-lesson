using EC_Site_kobayashi.DTO;
using System.Data.SqlClient;

namespace EC_Site_kobayashi.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

        public int Login(LoginDTO dto)
        {
            using (SqlConnection conn = new SqlConnection(Db.ConnectionString))
            {
                conn.Open();

                string sql = @"
                    SELECT UserId
                    FROM Users
                    WHERE Username = @Username
                    AND Password = @Password
                ";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Username", dto.Username);
                cmd.Parameters.AddWithValue("@Password", dto.Password);

                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    return (int)result;
                }

                return 0;
            }
        }

        public int AdminLogin(LoginDTO dto)
        {
            using (SqlConnection conn = new SqlConnection(Db.ConnectionString))
            {
                conn.Open();

                string sql = @"
                    SELECT AdminId
                    FROM Admins
                    WHERE AdminName = @Username
                    AND Password = @Password
                ";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Username", dto.Username);
                cmd.Parameters.AddWithValue("@Password", dto.Password);

                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    return (int)result;
                }

                return 0;
            }
        }

        public User GetUserById(int userId)
        {
            using (SqlConnection conn = new SqlConnection(Db.ConnectionString))
            {
                conn.Open();

                string sql = @"
                    SELECT UserId, Username, Email, Password
                    FROM Users
                    WHERE UserId = @UserId
                ";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@UserId", userId);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new User
                    {
                        UserId = (int)reader["UserId"],
                        Username = reader["Username"].ToString(),
                        Email = reader["Email"].ToString(),
                        Password = reader["Password"].ToString()
                    };
                }

                return null;
            }
        }

        public void UpdateUser(User user)
        {
            using (SqlConnection conn = new SqlConnection(Db.ConnectionString))
            {
                conn.Open();

                string sql = @"
                    UPDATE Users
                    SET Username = @Username,
                        Email = @Email,
                        Password = @Password
                    WHERE UserId = @UserId
                ";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Username", user.Username);
                cmd.Parameters.AddWithValue("@Email", user.Email);
                cmd.Parameters.AddWithValue("@Password", user.Password);
                cmd.Parameters.AddWithValue("@UserId", user.UserId);

                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteUser(int userId)
        {
            using (SqlConnection conn = new SqlConnection(Db.ConnectionString))
            {
                conn.Open();

                string sql = @"
                    DELETE FROM Users
                    WHERE UserId = @UserId
                ";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@UserId", userId);

                cmd.ExecuteNonQuery();
            }
        }
    }
}