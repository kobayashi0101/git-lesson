<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Index.aspx.cs" Inherits="EC_Site_kobayashi.Views.Index" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>商品一覧</title>
    <link rel="stylesheet" href="/CSS/common.css" />
    <link rel="stylesheet" href="/CSS/user.css" />
    <link rel="stylesheet" href="/CSS/product.css" />
</head>
<body>
    <form id="form1" runat="server">

        <div class="navbar">
            <a href="/Views/Index.aspx">商品一覧</a>
            <a href="/Views/Cart.aspx">カート中身</a>
            <a href="/Views/UserEdit.aspx">会員情報編集</a>
            <a href="/Views/Login.aspx">ログイン</a>
            <a href="/Views/Register.aspx">新規登録</a>
            <a href="/Views/Logout.aspx">ログアウト</a>
        </div>

        <h2>商品一覧</h2>

        <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>

        <div class="product-container">
            <asp:Repeater ID="rptProducts" runat="server">
                <ItemTemplate>
                    <div class="product-card">
                        <h3><%# Eval("Name") %></h3>

                        <p>
                            <strong>価格：</strong>
                            ¥<%# Eval("Price") %>
                        </p>

                        <p><%# Eval("Description") %></p>

                        <img src='<%# Eval("ImageUrl") %>' alt="商品画像" style="width:150px;" />

                        <br />

                        <a href='/Views/ProductDetails.aspx?id=<%# Eval("Id") %>'>
                            詳細を見る
                        </a>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>

    </form>
</body>
</html>