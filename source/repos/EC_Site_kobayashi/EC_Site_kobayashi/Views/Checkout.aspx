<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Checkout.aspx.cs" Inherits="EC_Site_kobayashi.Views.Checkout" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <title>購入画面</title>
    <link rel="stylesheet" href="/CSS/common.css" />
    <link rel="stylesheet" href="/CSS/user.css" />
    <link rel="stylesheet" href="/CSS/product.css" />
</head>
<body>
    <form id="form1" runat="server">

        <div class="navbar">
            <a href="/Views/Index.aspx">商品一覧</a>
            <a href="/Views/Cart.aspx">カート</a>
            <a href="/Views/Logout.aspx">ログアウト</a>
        </div>

        <h2>購入画面</h2>

        <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>

        <h3>注文内容</h3>

        <asp:Repeater ID="rptCheckout" runat="server">
            <ItemTemplate>
                <div class="product-card">
                    <h3><%# Eval("Name") %></h3>
                    <p>価格：¥<%# Eval("Price") %></p>
                    <p>数量：<%# Eval("Quantity") %></p>
                    <p>小計：¥<%# Eval("Subtotal") %></p>
                </div>
            </ItemTemplate>
        </asp:Repeater>

        <h3>合計：¥<asp:Label ID="lblTotal" runat="server"></asp:Label></h3>

        <hr />

        <h3>お客様情報</h3>

        氏名<br />
        <asp:TextBox ID="txtCustomerName" runat="server"></asp:TextBox>
        <br /><br />

        電話番号<br />
        <asp:TextBox ID="txtCustomerPhone" runat="server"></asp:TextBox>
        <br /><br />

        メールアドレス<br />
        <asp:TextBox ID="txtCustomerEmail" runat="server"></asp:TextBox>
        <br /><br />

        <asp:Button ID="btnPurchase" runat="server" Text="購入完了" OnClick="btnPurchase_Click" />

        <br /><br />
        <a href="/Views/Cart.aspx">カートへ戻る</a>

    </form>
</body>
</html>
