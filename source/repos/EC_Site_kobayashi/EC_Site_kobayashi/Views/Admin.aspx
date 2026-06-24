<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Admin.aspx.cs" Inherits="EC_Site_kobayashi.Views.Admin" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <title>管理者トップ</title>
    <link rel="stylesheet" href="/CSS/common.css" />
    <link rel="stylesheet" href="/CSS/user.css" />
</head>
<body>
    <form id="form1" runat="server">
        <h2>管理者トップ</h2>

        <p>管理者メニュー</p>

        <div style="display:flex; flex-direction:column; width:220px; gap:15px;">

            <a href="/Views/AdminProductAdd.aspx">商品を登録する</a>

            <a href="/Views/AdminProductList.aspx">登録されている商品</a>

            <a href="/Views/AdminOrderList.aspx">購入された商品</a>

            <asp:Button ID="btnLogout" runat="server" Text="ログアウト" OnClick="btnLogout_Click" />

        </div>
    </form>
</body>
</html>
