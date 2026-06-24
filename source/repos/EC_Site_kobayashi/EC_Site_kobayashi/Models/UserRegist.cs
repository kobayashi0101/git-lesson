using System.Data.SqlClient;
using EC_Site_kobayashi.DTO;

namespace EC_Site_kobayashi.Models
{
    public class UserRegist
    {
        public void Register(RegisterDTO dto)
        {
            using (SqlConnection conn =
                new SqlConnection(Db.ConnectionString))
            {
                string sql = @"
                    INSERT INTO Users
                    (
                        UserName,
                        Email,
                        Password
                    )
                    VALUES
                    (
                        @UserName,
                        @Email,
                        @Password
                    )
                ";

                SqlCommand cmd =
                    new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue(
                    "@UserName",
                    dto.UserName);

                cmd.Parameters.AddWithValue(
                    "@Email",
                    dto.Email);

                cmd.Parameters.AddWithValue(
                    "@Password",
                    dto.Password);

                conn.Open();

                cmd.ExecuteNonQuery();
            }
        }
    }
}