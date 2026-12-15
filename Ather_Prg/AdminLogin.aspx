<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AdminLogin.aspx.cs" Inherits="SignIn" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>DD MOTORS PVT. LTD. - A Division of DD Prem Pvt. Ltd. (AdminPanel)</title>
    <%--<link rel="shortcut icon" href="images/favicon.ico" />--%>
    <link href='http://fonts.googleapis.com/css?family=Marcellus+SC' rel='stylesheet' type='text/css'/>
    <link rel="stylesheet" href="css/signin.css" />
</head>
<body>
    <form id="form1" runat="server">
    <h2>
        Log In Here
    </h2>
    <asp:TextBox ID="txtUserName" runat="server" CssClass="text-field" placeholder="Login Id"></asp:TextBox>
    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="text-field" placeholder="Password"></asp:TextBox>
    <asp:Button ID="BtnSubmit" runat="server" Text="Log In" CssClass="button" onclick="BtnSubmit_Click" />
    </form>
</body>
</html>
