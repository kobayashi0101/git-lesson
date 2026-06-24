<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Cart.aspx.cs" Inherits="EC_Site_kobayashi.Views.Cart" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <title>カート</title>
    <link rel="stylesheet" href="/CSS/common.css" />
    <link rel="stylesheet" href="/CSS/user.css" />
    <link rel="stylesheet" href="/CSS/product.css" />
</head>
<body>
    <form id="form1" runat="server">

        <div class="navbar">
            <a href="/Views/Index.aspx">商品一覧</a>
            <a href="/Views/UserEdit.aspx">会員情報編集</a>
            <a href="/Views/Cart.aspx">カート</a>
            <a href="/Views/Logout.aspx">ログアウト</a>
        </div>

        <h2>カート</h2>

        <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>

        <asp:Repeater ID="rptCart" runat="server" OnItemCommand="rptCart_ItemCommand">
            <ItemTemplate>
                <div class="product-card">
                    <h3><%# Eval("Name") %></h3>
                    <p>価格：¥<%# Eval("Price") %></p>
                    <p>数量：<%# Eval("Quantity") %></p>
                    <p>小計：¥<%# Eval("Subtotal") %></p>

                    <asp:Button ID="btnIncrease" runat="server" Text="+"
                        CommandName="Increase"
                        CommandArgument='<%# Eval("ProductId") %>' />

                    <asp:Button ID="btnDecrease" runat="server" Text="-"
                        CommandName="Decrease"
                        CommandArgument='<%# Eval("ProductId") %>' />
                </div>
            </ItemTemplate>
        </asp:Repeater>

        <h3>合計：¥<asp:Label ID="lblTotal" runat="server"></asp:Label></h3>

        <asp:Button ID="btnCheckout" runat="server" Text="購入へ進む" OnClick="btnCheckout_Click" />

        <br /><br />
        <a href="/Views/Index.aspx">商品一覧へ戻る</a>

    </form>
</body>
</html>