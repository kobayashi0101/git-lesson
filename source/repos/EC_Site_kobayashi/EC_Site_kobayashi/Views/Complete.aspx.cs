using System;

namespace EC_Site_kobayashi.Views
{
    public partial class Complete : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("/Views/Login.aspx");
                return;
            }
        }
    }
}