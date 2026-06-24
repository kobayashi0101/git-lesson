<%@ Page Language="C#" AutoEventWireup="true" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>ログアウト</title>
    <link rel="stylesheet" href="/CSS/common.css" />
    <link rel="stylesheet" href="/CSS/user.css" />
</head>
<body class="logout-page">
    <div class="navbar">
        <a href="/Views/Login.aspx">ログイン</a>
        <a href="/Views/Register.aspx">新規登録</a>
        <a href="/Views/Logout.aspx">ログアウト</a>
    </div>

    <form id="form1" runat="server">
        <%
            if (IsPostBack)
            {
                Session.Clear();
                Session.Abandon();
                System.Web.Security.FormsAuthentication.SignOut();

                if (Request.Cookies[".ASPXAUTH"] != null)
                {
                    var cookie = new HttpCookie(".ASPXAUTH");
                    cookie.Expires = DateTime.Now.AddDays(-1);
                    Response.Cookies.Add(cookie);
                }

                Response.Redirect("/Views/Login.aspx?logout=success");
            }
        %>

        <div class="logout-message">
            <h2>ログアウトしますか？</h2>
            <input type="submit" value="ログアウト実行" class="btn" />
        </div>
    </form>
</body>
</html>