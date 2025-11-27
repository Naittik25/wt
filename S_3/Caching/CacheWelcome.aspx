<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CacheWelcome.aspx.cs" Inherits="CacheWelcome" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    <h1>Welcome : <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label></h1>
    <h1>
        Student Details are : -
        <asp:GridView ID="GridView1" runat="server"></asp:GridView>

    </h1>
    </div>
    </form>
</body>
</html>
