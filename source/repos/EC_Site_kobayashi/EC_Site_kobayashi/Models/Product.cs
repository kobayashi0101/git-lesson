using EC_Site_kobayashi.DTO;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace EC_Site_kobayashi.Models
{
    public class Product
    {
        public List<ProductDTO> GetProducts()
        {
            var list = new List<ProductDTO>();

            using (var conn = new SqlConnection(Db.ConnectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT ProductId, ProductName, Price, Stock FROM Products", conn);
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new ProductDTO
                    {
                        ProductId = (int)reader["ProductId"],
                        ProductName = reader["ProductName"].ToString(),
                        Price = (int)reader["Price"],
                        Stock = (int)reader["Stock"]
                    });
                }
            }

            return list;
        }
    }
}