<%@ Page Language="C#" MasterPageFile="~/Admin/AdminPage.master" AutoEventWireup="true" CodeFile="Reminder.aspx.cs" Inherits="Admin_Reminder" Title="Remider" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <link href="../Css/dhtmlcalendar.css" rel="stylesheet" type="text/css" />
    <link href="../Css/Utility.css" rel="stylesheet" type="text/css" />
    <script src="../js/dhtmlcalendar.js" type="text/javascript"></script>
</asp:Content>
<%--<asp:Content ID="Content2" ContentPlaceHolderID="cphAdminLeft" Runat="Server">
</asp:Content>--%>
<asp:Content ID="Content3" ContentPlaceHolderID="cphAdmin" Runat="Server">
<asp:UpdatePanel ID="upd1" runat="server"><ContentTemplate>
    <div>
    <table style="width:100%; border-color:#CEE3F6; border-width:2px; border-style:solid" class="text-font">
        <tr>
            <td height="20px" align="left" bgcolor="#D8D8D8" colspan="2"><strong>Reminder Info</strong></td>
        </tr>
        <tr>
            <td align="right" width="25%">
                Reminder Name:</td>
            <td align="left">
                        <asp:TextBox ID="txt_RemName" runat="server" MaxLength="20"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfv_RmName" runat="server" ControlToValidate="txt_RemName"
                                    Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </td>
        </tr>
        <tr>
            <td align="right" width="25%">
                Reminder Date :</td>
            <td align="left">
                        <asp:TextBox ID="txt_RemDate" runat="server" MaxLength="20"></asp:TextBox>
                        <img ID="img_RemDate" runat="server" 
                                    alt="" src="~/images/Calendar1.jpg" /><asp:RequiredFieldValidator 
                            ID="rfv_RemDate" runat="server" ControlToValidate="txt_RemDate"
                                    Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                                                        </td>
        </tr>
        <tr>
            <td align="right" width="25%">
                Reminder Time:</td>
            <td align="left">
                <table cellpadding="0" cellspacing="0" class="style1">
                    <tr>
                        <td width="15%">
                        <asp:DropDownList ID="ddl_RemHr" runat="server" Width="45px">
                        </asp:DropDownList>
                        &nbsp;(Hrs)</td>
                        <td>
                        <asp:DropDownList ID="ddl_RemMin" runat="server" Width="45px">
                        </asp:DropDownList>
                        &nbsp;(Min)</td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td colspan="2">
            <div>
                <table style="width:100%; border-color:#CEE3F6; border-width:2px; border-style:solid" class="text-font">
                    <tr>
                        <td height="20px" align="left" bgcolor="#A9D0F5"><strong>Reminder Description</strong></td>
                    </tr>
                    <tr>
                        <td align="center" valign="top">
                            <asp:TextBox ID="txt_RemDesc" runat="server" 
                                TextMode="MultiLine" SkinID="TxtMulti_Rem"></asp:TextBox>
                            (Mandatory)</td>
                    </tr>
                    <tr>
                        <td align="center">
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td align="center">
                <asp:Label ID="lbl_Msg" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="center" height="40px" bgcolor="#D8D8D8">
                        <asp:LinkButton ID="lbtn_add" runat="server" BorderStyle="None" 
                            CssClass="lnkSubmit" onclick="lbtn_add_Click">Add</asp:LinkButton>
                        &nbsp;&nbsp;
                        <asp:LinkButton ID="lbtn_Cancel" runat="server" BorderStyle="None" 
                            CssClass="lnkSubmit" onclick="lbtn_Cancel_Click">Close</asp:LinkButton>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;</td>
                    </tr>
                </table>
            </div>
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
</div>
</ContentTemplate></asp:UpdatePanel>
</asp:Content>

