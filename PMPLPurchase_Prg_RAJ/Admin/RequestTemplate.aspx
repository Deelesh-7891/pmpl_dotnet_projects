<%@ Page Title="Request Template" Language="C#" MasterPageFile="~/Admin/AdminPage.master" AutoEventWireup="true" ValidateRequest="false" CodeFile="RequestTemplate.aspx.cs" Inherits="Admin_RequestTemplate" %>
<%@ Register TagPrefix="FTB" Namespace="FreeTextBoxControls" Assembly="FreeTextBox" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<%--<asp:Content ID="Content2" ContentPlaceHolderID="cphAdminLeft" Runat="Server">
</asp:Content>--%>
<asp:Content ID="Content3" ContentPlaceHolderID="cphAdmin" Runat="Server">
    <asp:UpdatePanel ID="upd1" runat="server"><ContentTemplate>
    <div id="Maindiv">
    
    <table style="width:100%; border-color:#CEE3F6; border-width:2px; border-style:solid" class="text-font">
        <tr>
            <td colspan="4" height="20px" align="left" bgcolor="#D8D8D8"><strong>Request Template</strong></td>
        </tr>
        <tr>
            <td align="right">
                Template name:</td>
            <td align="left">
                        <asp:TextBox ID="txt_TempName" runat="server" MaxLength="20"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_tmpname" runat="server" 
                            ControlToValidate="txt_TempName" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </td>
            <td align="right">
                Template Comment:</td>
            <td align="left">
                        <asp:TextBox ID="txt_TempComment" runat="server" MaxLength="50"></asp:TextBox>
                        </td>
        </tr>
        <tr>
            <td align="right">
                Template Status:</td>
            <td align="left">
                        <asp:DropDownList ID="ddl_TempStatus" runat="server" Width="129px">
                            <asp:ListItem>Open</asp:ListItem>
                            <asp:ListItem>Close</asp:ListItem>
                            <asp:ListItem>OnHold</asp:ListItem>
                            <asp:ListItem>Resolved</asp:ListItem>
                        </asp:DropDownList>
                        </td>
            <td align="right">
                &nbsp;</td>
            <td align="left">
                        &nbsp;</td>
        </tr>
        <tr>
            <td align="center" colspan="4">
                &nbsp;</td>
        </tr>
        <tr>
            <td align="center" colspan="4">
            <div id="ReqDetails">
                <table style="width:100%; border-color:#CEE3F6; border-width:2px; border-style:solid" class="text-font">
                    <tr>
                        <td height="20px" align="left" bgcolor="#A9D0F5" colspan="4"><strong>Request Details</strong></td>
                    </tr>
                    <tr>
                        <td align="right">
                            Category:</td>
                        <td align="left">
                        <asp:DropDownList ID="ddl_Category" runat="server" Width="129px" 
                                AutoPostBack="True" onselectedindexchanged="ddl_Category_SelectedIndexChanged">
                        </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfv_cat" runat="server" 
                                ControlToValidate="ddl_Category" Display="Dynamic" ErrorMessage="*" 
                                InitialValue="0"></asp:RequiredFieldValidator>
                        </td>
                        <td align="right">
                            ItemCode:</td>
                        <td align="left">
                        <asp:DropDownList ID="ddl_ItemCode" runat="server" Width="129px">
                        </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfv_itemcode" runat="server" 
                                ControlToValidate="ddl_ItemCode" Display="Dynamic" ErrorMessage="*" 
                                InitialValue="0"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            SubCategory:</td>
                        <td align="left">
                        <asp:DropDownList ID="ddl_SubCategory" runat="server" Width="129px" 
                                AutoPostBack="True" 
                                onselectedindexchanged="ddl_SubCategory_SelectedIndexChanged">
                        </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfv_subcat" runat="server" 
                                ControlToValidate="ddl_SubCategory" Display="Dynamic" ErrorMessage="*" 
                                InitialValue="0"></asp:RequiredFieldValidator>
                        </td>
                        <td align="right">
                            &nbsp;</td>
                        <td align="left">
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td align="right">
                            Subject:</td>
                        <td align="left" colspan="3">
                        <asp:TextBox ID="txt_TempSubject" runat="server" MaxLength="20" Width="550px"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            Description:</td>
                        <td align="left" colspan="3">
                            <FTB:FreeTextBox ID="txt_TempDesc" runat="Server" ButtonSet="Office2003" 
                                Height="200px" OnSaveClick="lbtn_add_Click" InstallationErrorMessage="InlineMessage" 
                                Text="" Width="550px" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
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
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td align="center" colspan="4">
            <div id="Resolution">
                <table style="width:100%; border-color:#CEE3F6; border-width:2px; border-style:solid" class="text-font">
                    <tr>
                        <td align="left" height="20px" bgcolor="#D8D8D8" colspan="2"><strong>Resolution</strong></td>
                    </tr>
                    <tr>
                        <td align="right" width="12%">
                            &nbsp;</td>
                        <td>
                            <FTB:FreeTextBox ID="txt_Resolution" runat="Server" ButtonSet="Office2003" 
                                Height="200px" OnSaveClick="lbtn_add_Click" InstallationErrorMessage="InlineMessage" 
                                Text="" Width="550px" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;</td>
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
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td align="center" colspan="4">
                <asp:Label ID="lbl_Msg" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td align="center" height="40px" bgcolor="#D8D8D8" colspan="4">
                        <asp:LinkButton ID="lbtn_add" runat="server" BorderStyle="None" 
                            CssClass="lnkSubmit" onclick="lbtn_add_Click">Submit</asp:LinkButton>
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:LinkButton ID="lbtn_Close" runat="server" BorderStyle="None" 
                            CssClass="lnkSubmit" onclick="lbtn_Close_Click" CausesValidation="False">Close</asp:LinkButton>
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
    </table>
    
</div>
</ContentTemplate></asp:UpdatePanel>
</asp:Content>

