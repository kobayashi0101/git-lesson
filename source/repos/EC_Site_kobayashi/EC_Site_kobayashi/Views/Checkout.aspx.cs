using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace EC_Site_kobayashi.Views
{
    public partial class Checkout : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("/Views/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadCheckout();
            }
        }

        private void LoadCheckout()
        {
            int userId = (int)Session["UserId"];
            string connectionString = ConfigurationManager.ConnectionStrings["DB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"
                    SELECT
                        c.ProductId,
                        p.Name,
                        p.Price,
                        c.Quantity,
                        p.Price * c.Quantity AS Subtotal
                    FROM Cart c
                    JOIN Products p ON c.ProductId = p.Id
                    WHERE c.UserId = @UserId
                ";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        if (dt.Rows.Count == 0)
                        {
                            lblMessage.Text = "カートに商品がありません。";
                            btnPurchase.Visible = false;
                            return;
                        }

                        rptCheckout.DataSource = dt;
                        rptCheckout.DataBind();

                        decimal total = 0;

                        foreach (DataRow row in dt.Rows)
                        {
                            total += Convert.ToDecimal(row["Subtotal"]);
                        }

                        lblTotal.Text = total.ToString();
                    }
                }
            }
        }

        protected void btnPurchase_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text) ||
                string.IsNullOrWhiteSpace(txtCustomerPhone.Text) ||
                string.IsNullOrWhiteSpace(txtCustomerEmail.Text))
            {
                lblMessage.Text = "氏名、電話番号、メールアドレスを入力してください。";
                return;
            }

            int userId = (int)Session["UserId"];
            string connectionString = ConfigurationManager.ConnectionStrings["DB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                decimal totalAmount = GetTotalAmount(conn, userId);

                if (totalAmount <= 0)
                {
                    lblMessage.Text = "カートに商品がありません。";
                    return;
                }

                string insertOrderSql = @"
                    INSERT INTO Orders
                    (
                        UserId,
                        CustomerName,
                        CustomerPhone,
                        CustomerEmail,
                        TotalAmount,
                        OrderDate
                    )
                    OUTPUT INSERTED.OrderId
                    VALUES
                    (
                        @UserId,
                        @CustomerName,
                        @CustomerPhone,
                        @CustomerEmail,
                        @TotalAmount,
                        GETDATE()
                    )
                ";

                int orderId;

                using (SqlCommand insertOrderCmd = new SqlCommand(insertOrderSql, conn))
                {
                    insertOrderCmd.Parameters.AddWithValue("@UserId", userId);
                    insertOrderCmd.Parameters.AddWithValue("@CustomerName", txtCustomerName.Text.Trim());
                    insertOrderCmd.Parameters.AddWithValue("@CustomerPhone", txtCustomerPhone.Text.Trim());
                    insertOrderCmd.Parameters.AddWithValue("@CustomerEmail", txtCustomerEmail.Text.Trim());
                    insertOrderCmd.Parameters.AddWithValue("@TotalAmount", totalAmount);

                    orderId = Convert.ToInt32(insertOrderCmd.ExecuteScalar());
                }

                DataTable cartItems = GetCartItems(conn, userId);

                foreach (DataRow row in cartItems.Rows)
                {
                    string insertDetailSql = @"
                        INSERT INTO OrderDetails
                        (
                            OrderId,
                            ProductId,
                            ProductName,
                            Price,
                            Quantity,
                            Subtotal
                        )
                        VALUES
                        (
                            @OrderId,
                            @ProductId,
                            @ProductName,
                            @Price,
                            @Quantity,
                            @Subtotal
                        )
                    ";

                    using (SqlCommand detailCmd = new SqlCommand(insertDetailSql, conn))
                    {
                        detailCmd.Parameters.AddWithValue("@OrderId", orderId);
                        detailCmd.Parameters.AddWithValue("@ProductId", row["ProductId"]);
                        detailCmd.Parameters.AddWithValue("@ProductName", row["Name"]);
                        detailCmd.Parameters.AddWithValue("@Price", row["Price"]);
                        detailCmd.Parameters.AddWithValue("@Quantity", row["Quantity"]);
                        detailCmd.Parameters.AddWithValue("@Subtotal", row["Subtotal"]);

                        detailCmd.ExecuteNonQuery();
                    }
                }

                string deleteCartSql = @"
                    DELETE FROM Cart
                    WHERE UserId = @UserId
                ";

                using (SqlCommand deleteCmd = new SqlCommand(deleteCartSql, conn))
                {
                    deleteCmd.Parameters.AddWithValue("@UserId", userId);
                    deleteCmd.ExecuteNonQuery();
                }
            }

            Response.Redirect("/Views/Complete.aspx");
        }

        private decimal GetTotalAmount(SqlConnection conn, int userId)
        {
            string sql = @"
                SELECT SUM(p.Price * c.Quantity)
                FROM Cart c
                JOIN Products p ON c.ProductId = p.Id
                WHERE c.UserId = @UserId
            ";

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@UserId", userId);

                object result = cmd.ExecuteScalar();

                if (result == DBNull.Value || result == null)
                {
                    return 0;
                }

                return Convert.ToDecimal(result);
            }
        }

        private DataTable GetCartItems(SqlConnection conn, int userId)
        {
            string sql = @"
                SELECT
                    c.ProductId,
                    p.Name,
                    p.Price,
                    c.Quantity,
                    p.Price * c.Quantity AS Subtotal
                FROM Cart c
                JOIN Products p ON c.ProductId = p.Id
                WHERE c.UserId = @UserId
            ";

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@UserId", userId);

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }
    }
}