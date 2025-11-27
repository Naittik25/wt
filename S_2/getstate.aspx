<%@ Page Language="C#" AutoEventWireup="true" CodeFile="getstate.aspx.cs" Inherits="getstate" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <asp:Label ID="Label2" runat="server" Text="Label" ></asp:Label><br />
        <asp:Button ID="Button1" runat="server" Text="Getsession" OnClick="Button1_Click" />
        <asp:Button ID="Button2" runat="server" Text="Getcookies" OnClick="Button2_Click" />
        <asp:Button ID="Button3" runat="server" Text="GetQerystring" OnClick="Button3_Click" />
    </div>
        <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
    </form>
</body>
</html>
