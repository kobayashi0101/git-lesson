<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Complete.aspx.cs" Inherits="EC_Site_kobayashi.Views.Complete" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <title>購入完了</title>
    <meta http-equiv="refresh" content="3;url=/Views/Index.aspx" />
    <link rel="stylesheet" href="/CSS/common.css" />
    <link rel="stylesheet" href="/CSS/user.css" />
</head>
<body>
    <form id="form1" runat="server">
        <h2>購入が完了しました。</h2>

        <p>ご購入ありがとうございます。</p>
        <p>3秒後に商品一覧へ戻ります。</p>

        <a href="/Views/Index.aspx">今すぐ商品一覧へ戻る</a>
    </form>
</body>
</html>