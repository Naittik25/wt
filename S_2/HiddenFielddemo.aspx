<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HiddenFielddemo.aspx.cs" Inherits="HiddenFielddemo" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <h2>Hidden field demo</h2>
    <div>
        <asp:HiddenField ID="HiddenField1" runat="server" />
        <asp:PlaceHolder ID="PlaceHolder1" runat="server"></asp:PlaceHolder>
    </div>
    </form>
</body>
</html>
