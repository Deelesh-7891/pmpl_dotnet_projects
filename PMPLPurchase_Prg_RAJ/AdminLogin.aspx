<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AdminLogin.aspx.cs" Inherits="SignIn" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Prem Motors Pvt. Ltd. (AdminPanel)</title>
    <%--<link rel="shortcut icon" href="images/favicon.ico" />--%>
    <%--<link href='http://fonts.googleapis.com/css?family=Marcellus+SC' rel='stylesheet' type='text/css'/>
    <link rel="stylesheet" href="css/signin.css" />--%>
    <link href="Css/Main.css" rel="Stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
   <%-- <h2>
        Log In Here
    </h2>
    <asp:TextBox ID="txtUserName" runat="server" CssClass="text-field" placeholder="Login Id"></asp:TextBox>
    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="text-field" placeholder="Password"></asp:TextBox>
    <asp:Button ID="BtnSubmit" runat="server" Text="Log In" CssClass="button" onclick="BtnSubmit_Click" />--%>

        <div id="Container" style="padding-top:20px;">
        <table width="959" border="0" align="center" cellpadding="0" cellspacing="0" id="Table_01">
	<tr>
		<td height="23" colspan="4" bgcolor="#ffffff">&nbsp;</td>
	</tr>
	<tr>
		<td height="23" colspan="4" bgcolor="#1082A5">&nbsp;</td>
	</tr>
	<tr>
		<td width="5" bgcolor="#1082A5">&nbsp;</td>
		<td>
			<img src="./images/login-image_03  (2).gif" width="584" height="414" alt="">
		</td>
		<td width="366" height="141" align="center" valign="top" background="./images/login-image_04.gif">
		<table class="txt-Font" align="center" width="300px">
                <tr>
                    <td colspan="2" align="center" height="120px">
                        <asp:Image ID="Image1" runat="server" ImageUrl="~/Admin/Admin_images/Logo-PPAP.png" />
                    </td>
                </tr>
                <tr>
                    <td align="right" height="25px" width="80px">
                        </td>
                    <td>
                        </td>
                </tr>
                <tr>
                    <td align="right" height="25px" width="80px">Login Name:</td>
                    <td>
                        <asp:TextBox ID="txt_Login" runat="server" Width="150px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_Login" runat="server" 
                            ControlToValidate="txt_Login" ErrorMessage="*"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td align="right" height="25px">Password:</td>
                    <td>
                        <asp:TextBox ID="txt_Password" runat="server" TextMode="Password" Width="150px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_Password" runat="server" ControlToValidate="txt_Password" ErrorMessage="*"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td align="right" height="25px">
                    </td>
                    <td>
                        <asp:Label ID="lbl_Msg" runat="server" ForeColor="Red"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                    </td>
                    <td >
                        <asp:Button ID="btn_login" runat="server" onclick="btn_login_Click" Text="Login" Width="80px" />
                    </td>
                </tr>
            </table>
		</td>
		<td width="5" bgcolor="#1082A5">&nbsp;</td>
	</tr>
	<tr>
		<td height="52" colspan="2" bgcolor="#1082A5" class="loginfot">Copyright @ 2020, All right reserved.</td>
		<td height="40" colspan="2" bgcolor="#1082A5" class="loginfot" align="right"> All Rights Reserved <a href="http://Premmotors.com">Prem Motors - IT Department</a></td>
	</tr>
</table>
    </div>
    </form>
</body>
</html>
