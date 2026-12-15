<%@ Page Language="C#" MasterPageFile="~/Admin/AdminPage.master" AutoEventWireup="true" CodeFile="ChangePswd.aspx.cs" Inherits="Admin_ChangePswd" Title="Change Password" %>
<%--<%@ Register Src="~/Admin/UserControls/ucTicketMenu.ascx" TagPrefix="my" TagName="uc" %>
--%>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
        .style2
        {
            height: 24px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphAdmin" Runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table style="width:100%;">
                <tr>
                    <td align="right" class="style2">
                        </td>
                    <td class="style2">
                        </td>
                    <td class="style2">
                        </td>
                </tr>
                <tr>
                    <td align="right">
                        User Name:</td>
                    <td align="left">
                        <asp:DropDownList ID="ddl_User" runat="server" 
                            >
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfv_User" runat="server" 
                            ControlToValidate="ddl_User" ErrorMessage="*" InitialValue="0"></asp:RequiredFieldValidator>
                    </td>
                    <td>
                        &nbsp;</td>
                </tr>
                <tr id="currentpwd" runat="server">
                    <td align="right">
                        Current Password:</td>
                    <td align="left">
                        <asp:TextBox ID="txt_CurrentPswd" runat="server" TextMode="Password"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_CurrentPswd" runat="server" 
                            ControlToValidate="txt_CurrentPswd" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                    </td>
                    <td>
                        &nbsp;</td>
                </tr>
                <tr>
                    <td align="right">
                        New Password:</td>
                    <td align="left">
                        <asp:TextBox ID="txt_NewPswd" runat="server" TextMode="Password"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_NewPswd" runat="server" 
                            ControlToValidate="txt_NewPswd" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                    </td>
                    <td>
                        &nbsp;</td>
                </tr>
                <tr runat="server" id="Confrmpwd">
                    <td align="right">
                        Confirm Password:</td>
                    <td align="left">
                        <asp:TextBox ID="txt_ConfirmPswd" runat="server" TextMode="Password"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_ConfirmPswd" runat="server" 
                            ControlToValidate="txt_ConfirmPswd" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                        <asp:CompareValidator ID="cv_ConfirmPswd" runat="server" 
                            ControlToCompare="txt_NewPswd" ControlToValidate="txt_ConfirmPswd" 
                            ErrorMessage="* Password does not match"></asp:CompareValidator>
                    </td>
                    <td>
                        &nbsp;</td>
                </tr>
                <tr>
                    <td align="right">
                        &nbsp;</td>
                    <td align="left">
                        <asp:Label ID="lbl_Msg" runat="server" SkinID="RedLableSkin"></asp:Label>
                    </td>
                    <td>
                        &nbsp;</td>
                </tr>
                <tr>
                    <td align="right">
                        &nbsp;</td>
                    <td align="left">
                        <asp:LinkButton ID="lbtn_ChangePswd" runat="server" BorderStyle="None" 
                            CssClass="lnkSubmit" onclick="lbtn_ChangePswd_Click" Width="125px">Change 
                        Password</asp:LinkButton>
                    </td>
                    <td>
                        &nbsp;</td>
                </tr>
                <tr>
                    <td>
                        &nbsp;</td>
                    <td>
                        </td>
                    <td>
                        &nbsp;</td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<%--<asp:Content ID="Content3" ContentPlaceHolderID="cphAdminLeft" Runat="Server">

    <my:uc ID="uc1" runat="server" />

</asp:Content>--%>