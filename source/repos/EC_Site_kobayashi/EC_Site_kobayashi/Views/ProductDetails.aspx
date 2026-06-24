<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ProductDetails.aspx.cs" Inherits="EC_Site_kobayashi.Views.ProductDetails" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <title>商品詳細</title>
    <link rel="stylesheet" href="/CSS/common.css" />
    <link rel="stylesheet" href="/CSS/user.css" />
    <link rel="stylesheet" href="/CSS/product.css" />
</head>
<body>
    <form id="form1" runat="server">

        <div class="navbar">
            <a href="/Views/Index.aspx">商品一覧</a>
            <a href="/Views/UserEdit.aspx">会員情報編集</a>
            <a href="/Views/Logout.aspx">ログアウト</a>
        </div>

        <h2>商品詳細</h2>

        <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>

        <br /><br />

        <asp:Image ID="imgProduct" runat="server" Width="200px" />
        <br /><br />

        <strong>商品名：</strong>
        <asp:Label ID="lblName" runat="server"></asp:Label>
        <br /><br />

        <strong>価格：</strong>
        ¥<asp:Label ID="lblPrice" runat="server"></asp:Label>
        <br /><br />

        <strong>説明：</strong>
        <asp:Label ID="lblDescription" runat="server"></asp:Label>
        <br /><br />

        <asp:Button ID="btnAddCart" runat="server" Text="カートに追加" OnClick="btnAddCart_Click" />

        <br /><br />

        <a href="/Views/Index.aspx">商品一覧へ戻る</a>
    </form>
</body>
</html>