<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Cache1.aspx.cs" Inherits="Cache1" %>
<%@ OutputCache Duration="30" VaryByParam="None"  %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <h1>Cache Demo</h1>
        <h1>&nbsp;</h1>
        <h1>Client time : 
        <script>
            document.write(Date());
        </script>
            </h1>
        <p>&nbsp;</p>
        <h1>
            <asp:Label ID="Label1" runat="server" Text="Sever Time : "></asp:Label></h1>
       
    </div>
    </form>
</body>
</html>
