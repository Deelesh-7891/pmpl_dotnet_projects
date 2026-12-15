<%@ Page Language="C#" MasterPageFile="~/Admin/Masters/AdminMaster.master" AutoEventWireup="true" CodeFile="MailServerDetail.aspx.cs" Inherits="Admin_Masters_MailServerDetail" Title="Admin: MailServer Details" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphAdmin" Runat="Server">
<div>
<asp:UpdatePanel ID="updt1" runat="server"><ContentTemplate>
    <table style="width:100%;" class="text-font">
        <tr>
            <td height="20px" align="left" bgcolor="#D8D8D8" colspan="2"><strong>Server Details</strong></td>
        </tr>
        <tr>
            <td align="right" width="45%">
                &nbsp;</td>
            <td align="left">
                &nbsp;</td>
        </tr>
        <tr>
            <td align="right">
                SMTP MailServer:
            </td>
            <td align="left">
                <asp:TextBox ID="txt_Mailserver" runat="server" MaxLength="15"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfv_mailserver" runat="server" 
                    ControlToValidate="txt_Mailserver" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td align="right">
                SMTP UserName: </td>
            <td align="left">
                <asp:TextBox ID="txt_UserName" runat="server" MaxLength="50"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfv_username" runat="server" 
                    ControlToValidate="txt_UserName" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td align="right">
                SMTP Password: </td>
            <td align="left">
                <asp:TextBox ID="txt_Pwd" runat="server" TextMode="Password" MaxLength="25"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfv_Pwd" runat="server" 
                    ControlToValidate="txt_Pwd" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr id="MailTO" runat="server">
            <td align="right">
                Email To:</td>
            <td align="left">
                <asp:TextBox ID="txt_EmailTo" runat="server" MaxLength="60"></asp:TextBox>
                <asp:RegularExpressionValidator ID="RV_EmailTo" runat="server" 
                    BorderStyle="None" ControlToValidate="txt_EmailTo" 
                    ErrorMessage="Invalid EmailID" 
                    ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
            </td>
        </tr>
        <tr id="mailFrom" runat="server">
            <td align="right">
                Email From:</td>
            <td align="left">
                <asp:TextBox ID="txt_EmailFrm" runat="server" MaxLength="60"></asp:TextBox>
                <asp:RegularExpressionValidator ID="Rv_EmailFrom" runat="server" 
                    ControlToValidate="txt_EmailFrm" ErrorMessage="Invalid EmailId" 
                    ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
            </td>
        </tr>
        <tr>
            <td align="right">
                &nbsp;</td>
            <td align="left">
                &nbsp;</td>
        </tr>
        <tr>
            <td align="center" colspan="2">
                <asp:Label ID="lbl_Msg" runat="server" SkinID="RedLableSkin"></asp:Label>
            </td>
        </tr>
        <tr id="btnfalse" runat="server">
            <td align="center" colspan="2">
                <asp:LinkButton ID="lbtn_add" runat="server" BorderStyle="None" 
                    CssClass="lnkSubmit" onclick="lbtn_add_Click">Submit</asp:LinkButton>
                &nbsp;&nbsp;&nbsp;&nbsp;
                <asp:LinkButton ID="lbtn_cancel" runat="server" BorderStyle="None" 
                    CausesValidation="False" CssClass="lnkSubmit" onclick="lbtn_cancel_Click">Close</asp:LinkButton>
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
    </table>
</ContentTemplate></asp:UpdatePanel>
</div>
</asp:Content>
