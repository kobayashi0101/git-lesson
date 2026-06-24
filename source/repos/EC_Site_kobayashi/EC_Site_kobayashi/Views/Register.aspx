<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="EC_Site_kobayashi.Views.Register" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>新規登録</title>
    <meta charset="utf-8" />
    <link rel="stylesheet" href="/CSS/common.css" />
    <link rel="stylesheet" href="/CSS/user.css" />
</head>
<body class="register-page">
    <form id="form1" runat="server">
        <h2>新規登録</h2>

        <asp:Label ID="lblError" runat="server" ForeColor="Red"></asp:Label>

        <div class="form-group">
            <label>ユーザー名</label>
            <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control"></asp:TextBox>
        </div>

        <div class="form-group">
            <label>メールアドレス</label>
            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email"></asp:TextBox>
        </div>

        <div class="form-group">
            <label>パスワード</label>
            <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
        </div>

        <div class="form-group">
            <label>確認用パスワード</label>
            <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
        </div>

        <asp:Button ID="btnRegister" runat="server" Text="登録" CssClass="btn" OnClick="btnRegister_Click" />

        <div class="login-link">
            <p>すでにアカウントをお持ちの方は <a href="/Views/Login.aspx">ログイン</a></p>
        </div>
    </form>
</body>
</html>