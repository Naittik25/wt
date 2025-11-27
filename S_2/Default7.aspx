<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default7.aspx.cs" Inherits="Default7" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        Id : <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
        <br />
        Name : <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
        <br />
        Sem : <asp:TextBox ID="TextBox3" runat="server"></asp:TextBox>
        <br />
        Dept : <asp:TextBox ID="TextBox4" runat="server"></asp:TextBox>
        <br />
        <br />
        <asp:Button ID="Button1" runat="server" Text="Disp" OnClick="Button1_Click" />
        <asp:Button ID="Button2" runat="server" Text="Insert" OnClick="Button2_Click" />
        <asp:Button ID="Button3" runat="server" Text="Update" OnClick="Button3_Click" />
        <asp:Button ID="Button4" runat="server" Text="Delete" OnClick="Button4_Click" />
        <br />
        <asp:GridView ID="GridView1" runat="server"></asp:GridView>
    </div>
    </form>
</body>
</html>
