<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="EC_Site_kobayashi.Views.Login" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>ログイン</title>
</head>
<body>
    <form id="form1" runat="server" autocomplete="off">

        <% if (Request.QueryString["logout"] == "success") { %>
            <div id="logoutMessage" style="color: green; margin-bottom: 10px;">
                ログアウトしました。
            </div>

            <script>
                setTimeout(function () {
                    var msg = document.getElementById('logoutMessage');
                    if (msg) {
                        msg.style.display = 'none';
                    }
                }, 3000);
            </script>
        <% } %>

        <h2>ログイン</h2>

        <asp:Label ID="lblError" runat="server" ForeColor="Red"></asp:Label>

        <div>
            ユーザー名：
            <asp:TextBox
                ID="txtUsername"
                runat="server"
                AutoCompleteType="Disabled">
            </asp:TextBox>
        </div>

        <div>
            パスワード：
            <asp:TextBox
                ID="txtPassword"
                runat="server"
                TextMode="Password"
                AutoCompleteType="Disabled">
            </asp:TextBox>
        </div>

        <br />
      <a href="/Views/Register.aspx"style="margin-right:20px;">
      新規登録はこちら
      </a>

        <asp:Button
            ID="btnLogin"
            runat="server"
            Text="ログイン"
            OnClick="btnLogin_Click" />

        <hr />

        <div>
            セッション状態：
            <%= Session["UserId"] == null ? "セッションなし" : "セッションあり" %>
        </div>

    </form>
</body>
</html>