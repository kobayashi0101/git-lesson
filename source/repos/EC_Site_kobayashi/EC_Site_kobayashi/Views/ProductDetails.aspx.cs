using System;
using System.Configuration;
using System.Data.SqlClient;

namespace EC_Site_kobayashi.Views
{
    public partial class ProductDetails : System.Web.UI.Page
    {
        private int ProductId
        {
            get
            {
                int id;
                if (int.TryParse(Request.QueryString["id"], out id))
                {
                    return id;
                }
                return 0;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("/Views/Login.aspx");
                return;
            }

            if (ProductId == 0)
            {
                lblMessage.Text = "商品IDが取得できませんでした。";
                btnAddCart.Visible = false;
                return;
            }

            if (!IsPostBack)
            {
                LoadProduct();
            }
        }

        private void LoadProduct()
        {
            string connectionString =
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"
                    SELECT
                        Id,
                        Name,
                        Price,
                        Description,
                        ImageUrl
                    FROM Products
                    WHERE Id = @Id
                ";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", ProductId);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblName.Text = reader["Name"].ToString();
                            lblPrice.Text = reader["Price"].ToString();
                            lblDescription.Text = reader["Description"].ToString();
                            imgProduct.ImageUrl = reader["ImageUrl"].ToString();
                        }
                        else
                        {
                            lblMessage.Text = "商品が見つかりませんでした。";
                            btnAddCart.Visible = false;
                        }
                    }
                }
            }
        }

        protected void btnAddCart_Click(object sender, EventArgs e)
        {
            int userId = (int)Session["UserId"];

            string connectionString =
                ConfigurationManager.ConnectionStrings["DB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string checkSql = @"
                    SELECT COUNT(*)
                    FROM Cart
                    WHERE UserId = @UserId
                    AND ProductId = @ProductId
                ";

                using (SqlCommand checkCmd = new SqlCommand(checkSql, conn))
                {
                    checkCmd.Parameters.AddWithValue("@UserId", userId);
                    checkCmd.Parameters.AddWithValue("@ProductId", ProductId);

                    int count = (int)checkCmd.ExecuteScalar();

                    if (count == 0)
                    {
                        string insertSql = @"
                            INSERT INTO Cart
                            (
                                UserId,
                                ProductId,
                                Quantity
                            )
                            VALUES
                            (
                                @UserId,
                                @ProductId,
                                1
                            )
                        ";

                        using (SqlCommand insertCmd = new SqlCommand(insertSql, conn))
                        {
                            insertCmd.Parameters.AddWithValue("@UserId", userId);
                            insertCmd.Parameters.AddWithValue("@ProductId", ProductId);
                            insertCmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        string updateSql = @"
                            UPDATE Cart
                            SET Quantity = Quantity + 1
                            WHERE UserId = @UserId
                            AND ProductId = @ProductId
                        ";

                        using (SqlCommand updateCmd = new SqlCommand(updateSql, conn))
                        {
                            updateCmd.Parameters.AddWithValue("@UserId", userId);
                            updateCmd.Parameters.AddWithValue("@ProductId", ProductId);
                            updateCmd.ExecuteNonQuery();
                        }
                    }
                }
            }

            lblMessage.ForeColor = System.Drawing.Color.Green;
            lblMessage.Text = "カートに追加しました。";
        }
    }
}