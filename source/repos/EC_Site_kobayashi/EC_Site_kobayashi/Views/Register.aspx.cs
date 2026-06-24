using System;
using System.Configuration;
using System.Data.SqlClient;

namespace EC_Site_kobayashi.Views
{
    public partial class Register : System.Web.UI.Page
    {
        protected void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();
            string confirmPassword = txtConfirmPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                lblError.Text = "すべての項目を入力してください。";
                return;
            }

            if (password != confirmPassword)
            {
                lblError.Text = "パスワードが一致しません。";
                return;
            }

            string connectionString =
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string checkSql = @"
                    SELECT COUNT(*)
                    FROM Users
                    WHERE Username = @Username OR Email = @Email
                ";

                using (SqlCommand checkCmd = new SqlCommand(checkSql, conn))
                {
                    checkCmd.Parameters.AddWithValue("@Username", username);
                    checkCmd.Parameters.AddWithValue("@Email", email);

                    int count = (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        lblError.Text = "このユーザー名またはメールアドレスはすでに登録されています。";
                        return;
                    }
                }

                string insertSql = @"
                    INSERT INTO Users (Username, Password, Email)
                    VALUES (@Username, @Password, @Email)
                ";

                using (SqlCommand cmd = new SqlCommand(insertSql, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Password", password);
                    cmd.Parameters.AddWithValue("@Email", email);

                    cmd.ExecuteNonQuery();
                }
            }

            Response.Redirect("/Views/Login.aspx?register=success");
        }
    }
}