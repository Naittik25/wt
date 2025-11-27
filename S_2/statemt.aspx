<%@ Page Language="C#" AutoEventWireup="true" CodeFile="statemt.aspx.cs" Inherits="statemt" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
    </div>
        <asp:Button ID="Button1" runat="server" Text="SetSession" OnClick="Button1_Click" />
        <asp:Button ID="Button2" runat="server" Text="SetCookies" OnClick="Button2_Click" />
        <asp:Button ID="Button3" runat="server" Text="QueryString" OnClick="Button3_Click" />
    </form>
</body>
</html>
