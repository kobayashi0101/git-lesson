<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UserEdit.aspx.cs" Inherits="EC_Site_kobayashi.Views.UserEdit" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <title>会員情報編集</title>
</head>
<body>
    <form id="form1" runat="server">
        <h2>会員情報編集</h2>

        <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
        <br /><br />

        ユーザー名<br />
        <asp:TextBox ID="txtUsername" runat="server"></asp:TextBox>
        <br /><br />

        メールアドレス<br />
        <asp:TextBox ID="txtEmail" runat="server"></asp:TextBox>
        <br /><br />

        パスワード<br />
        <asp:TextBox ID="txtPassword" runat="server"></asp:TextBox>
        <br /><br />

        <asp:Button ID="btnUpdate" runat="server" Text="更新" OnClick="btnUpdate_Click" />
        <asp:Button ID="btnDelete" runat="server" Text="削除" OnClick="btnDelete_Click" />

        <br /><br />
        <a href="UserMenu.aspx">メニューに戻る</a>
    </form>
</body>
</html>