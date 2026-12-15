<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Test_SMS.aspx.cs" Inherits="Test_SMS" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
        <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
    
    </div>
    <asp:TextBox ID="txtSMSBody" runat="server" Height="168px" TextMode="MultiLine" 
        Width="339px"></asp:TextBox>
    <p>
        index<asp:Button ID="btn_SendMe" runat="server" onclick="btn_SendMe_Click" 
            Text="Button" />
    </p>
    </form>
</body>
</html>
