using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace EC_Site_kobayashi.Views
{
    public partial class Cart : System.Web.UI.Page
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
                LoadCart();
            }
        }

        private void LoadCart()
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

                        rptCart.DataSource = dt;
                        rptCart.DataBind();

                        decimal total = 0;

                        foreach (DataRow row in dt.Rows)
                        {
                            total += Convert.ToDecimal(row["Subtotal"]);
                        }

                        lblTotal.Text = total.ToString();

                        if (dt.Rows.Count == 0)
                        {
                            lblMessage.Text = "カートに商品がありません。";
                            btnCheckout.Visible = false;
                        }
                        else
                        {
                            lblMessage.Text = "";
                            btnCheckout.Visible = true;
                        }
                    }
                }
            }
        }

        protected void rptCart_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
        {
            int userId = (int)Session["UserId"];
            int productId = int.Parse(e.CommandArgument.ToString());

            string connectionString = ConfigurationManager.ConnectionStrings["DB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                if (e.CommandName == "Increase")
                {
                    string sql = @"
                        UPDATE Cart
                        SET Quantity = Quantity + 1
                        WHERE UserId = @UserId
                        AND ProductId = @ProductId
                    ";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserId", userId);
                        cmd.Parameters.AddWithValue("@ProductId", productId);
                        cmd.ExecuteNonQuery();
                    }
                }
                else if (e.CommandName == "Decrease")
                {
                    string checkSql = @"
                        SELECT Quantity
                        FROM Cart
                        WHERE UserId = @UserId
                        AND ProductId = @ProductId
                    ";

                    int quantity = 0;

                    using (SqlCommand checkCmd = new SqlCommand(checkSql, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@UserId", userId);
                        checkCmd.Parameters.AddWithValue("@ProductId", productId);

                        object result = checkCmd.ExecuteScalar();

                        if (result != null)
                        {
                            quantity = Convert.ToInt32(result);
                        }
                    }

                    if (quantity > 1)
                    {
                        string updateSql = @"
                            UPDATE Cart
                            SET Quantity = Quantity - 1
                            WHERE UserId = @UserId
                            AND ProductId = @ProductId
                        ";

                        using (SqlCommand updateCmd = new SqlCommand(updateSql, conn))
                        {
                            updateCmd.Parameters.AddWithValue("@UserId", userId);
                            updateCmd.Parameters.AddWithValue("@ProductId", productId);
                            updateCmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        string deleteSql = @"
                            DELETE FROM Cart
                            WHERE UserId = @UserId
                            AND ProductId = @ProductId
                        ";

                        using (SqlCommand deleteCmd = new SqlCommand(deleteSql, conn))
                        {
                            deleteCmd.Parameters.AddWithValue("@UserId", userId);
                            deleteCmd.Parameters.AddWithValue("@ProductId", productId);
                            deleteCmd.ExecuteNonQuery();
                        }
                    }
                }
            }

            LoadCart();
        }

        protected void btnCheckout_Click(object sender, EventArgs e)
        {
            Response.Redirect("/Views/Checkout.aspx");
        }
    }
}