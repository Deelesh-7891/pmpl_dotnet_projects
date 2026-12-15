<%@ Page Language="C#" AutoEventWireup="true" CodeFile="User_Login.aspx.cs" Inherits="Inc_Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
     <title>DD MOTORS PVT. LTD. - A Division of DD Prem Pvt. Ltd.-INSURANCE RECEIPT</title>
     <link rel="shortcut icon" href="images/dd_icon.png" />
     <meta name="viewport" content="width=device-width,initial-scale=1,maximum-scale=1,user-scalable=no"/>
     <link href="Content/bootstrap.min.css" rel="stylesheet" />
     <script src="Scripts/jquery-3.0.0.min.js"></script>
     <script src="Scripts/bootstrap.min.js"></script>

</head>
<body>
    <form id="form1" runat="server">
        <div style=" width:850px; margin:0 auto;">
    <div style="width:400px; float:left; border-bottom:1px solid;">
        <img src="images/ather.png" alt="DD Prem P. Ltd." />
         <div style="text-align:center;background-color:lightyellow;">Customer Receipts</div>
    </div>
        <div class="jumbotron text-center" style="width: 250px; background-color:lightyellow;">
            <h2 class="form-signin-heading">Login</h2>
            <br />
             <div>
            <asp:DropDownList ID="DrpSalePoint" runat="server"  CssClass="form-control"></asp:DropDownList>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Transaction Date can not be Blank!" ControlToValidate="DrpSalePoint" ValidationGroup="val" InitialValue="Select SalePoint">*</asp:RequiredFieldValidator>
        </div>
            <asp:TextBox ID="txtUserName" runat="server" CssClass="form-control" placeholder="Enter Username"  required />
            <br />
            <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control" placeholder="Enter Password" required />
            <div class="checkbox">
                <asp:CheckBox ID="chkRememberMe" Text="Remember Me" runat="server" />
            </div>
            <asp:Button ID="BtnSubmit" Text="Login" runat="server" Class="btn btn-primary" OnClick="BtnSubmit_Click" />
            <br />
            <br />
            <div id="dvMessage" runat="server" visible="false" class="alert alert-danger">
                <strong>Error!</strong><asp:Label ID="lblMessage" runat="server" />
            </div>
        </div>
            </div>
    </form>
</body>
</html>
