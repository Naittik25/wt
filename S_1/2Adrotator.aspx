<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default10.aspx.cs" Inherits="Default10" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    <h1>Tourism Advertisement</h1>
        <asp:AdRotator ID="AdRotator1" runat="server" AdvertisementFile="~/Adfile.xml" Target="_blank" KeywordFilter="Lake" />
    </div>
    </form>
</body>
</html>