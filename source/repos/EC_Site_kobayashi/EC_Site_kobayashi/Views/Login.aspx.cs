using EC_Site_kobayashi.DTO;
using EC_Site_kobayashi.Models;
using System;

namespace EC_Site_kobayashi.Views
{
    public partial class Login : System.Web.UI.Page
    {
        private readonly User _userModel = new User();

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            LoginDTO dto = new LoginDTO
            {
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text.Trim()
            };

            int userId = _userModel.Login(dto);

            if (userId > 0)
            {
                Session["UserId"] = userId;
                Session["Username"] = dto.Username;

                Response.Redirect("/Views/Index.aspx");
                return;
            }

            int adminId = _userModel.AdminLogin(dto);

            if (adminId > 0)
            {
                Session["AdminId"] = adminId;
                Session["AdminName"] = dto.Username;

                Response.Redirect("/Views/Admin.aspx");
                return;
            }

            lblError.Text = "ユーザー名またはパスワードが違います。";
        }
    }
}