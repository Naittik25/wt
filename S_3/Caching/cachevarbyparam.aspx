<%@ Page Language="C#" AutoEventWireup="true" CodeFile="cachevarbyparam.aspx.cs" Inherits="cachevarbyparam" %>
<%@ OutputCache Duration="30" VaryByParam="DropDownList1" VaryByCustom="Browser" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .auto-style1 {
            width: 232px;
            height: 152px;
            position: absolute;
            top: 204px;
            left: 45px;
            z-index: 1;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        Client Time : 
        <script type="text/javascript">
            document.write(Date());
        </script><br />
        Server Time : <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
        <br /><br /><br />
      Select Sem :   <asp:DropDownList ID="DropDownList1" runat="server" AutoPostBack="True" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged">
            <asp:ListItem Text="All" Value="All" Selected="True">All</asp:ListItem>
            <asp:ListItem Text="1" Value="1">1</asp:ListItem>
            <asp:ListItem Text="2" Value="2">2</asp:ListItem>
            <asp:ListItem Text="3" Value="3">3</asp:ListItem>
            <asp:ListItem Text="4" Value="4">4</asp:ListItem>
        </asp:DropDownList>
    </div>
        <asp:GridView ID="GridView1" runat="server" CssClass="auto-style1">
        </asp:GridView>
    </form>
</body>
</html>
