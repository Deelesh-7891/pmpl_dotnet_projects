<%@ Page Language="C#" MasterPageFile="~/Admin/AdminPage.master" AutoEventWireup="true" CodeFile="SLAList.aspx.cs" Inherits="Admin_SLAList" Title="SLA Master" %>

<%--<%@ Register src="UserControls/ucAdmin.ascx" tagname="ucAdmin" tagprefix="uc1" %>
--%>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<%--<asp:Content ID="Content2" ContentPlaceHolderID="cphAdminLeft" Runat="Server">
    <uc1:ucAdmin ID="ucAdmin1" runat="server" />
</asp:Content>--%>
<asp:Content ID="Content3" ContentPlaceHolderID="cphAdmin" Runat="Server">
    <table  class="text-font" bgcolor="#E8E8E8"  width="100%">
        <tr>
            <td colspan="2" align="left" class="td-bg">
                &nbsp;
                SLA List</td>
        </tr>
        <tr>
            <td align="left">
                <asp:LinkButton ID="lbtn_AddNew" runat="server" CssClass="lnkSubmit" 
                    Width="100px" onclick="lbtn_AddNew_Click">Add New SLA</asp:LinkButton>
            &nbsp;&nbsp;
                <asp:LinkButton ID="lbtn_Delete" runat="server" CssClass="lnkSubmit" 
                    onclick="lbtn_Delete_Click" Width="60px">Delete</asp:LinkButton>
            </td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td align="left">
                <asp:Label ID="lbl_Msg" runat="server" SkinID="RedLableSkin"></asp:Label>
            </td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td>
                <asp:GridView ID="Gv_SLA" runat="server" AutoGenerateColumns="False" 
                    Width="100%" onrowcreated="Gv_SLA_RowCreated" 
                    onrowdatabound="Gv_SLA_RowDataBound" onrowdeleting="Gv_SLA_RowDeleting" 
                    DataKeyNames="SLAName">
                    <Columns>
                        <asp:BoundField HeaderText="S. No" />
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:CheckBox ID="chk_Delete" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField HeaderText="SLA Name" DataField="SLAName" />
                        <asp:BoundField DataField="ResolutionTime" HeaderText="Resolution Time" />
                        <asp:BoundField DataField="ResponseTime" HeaderText="Response Time" />
                        <asp:BoundField DataField="Status" HeaderText="Status" />
                        <asp:HyperLinkField DataNavigateUrlFields="SLAName" 
                            DataNavigateUrlFormatString="~/Admin/SLADetails.aspx?slaname={0}" Text="Edit">
                        <ItemStyle HorizontalAlign="Center" />
                        </asp:HyperLinkField>
                        <asp:ButtonField CommandName="Delete" Text="Delete" >
                        <ItemStyle HorizontalAlign="Center" />
                        </asp:ButtonField>
                        <asp:ButtonField CommandName="Delete" Text="Put In" >
                        <ItemStyle HorizontalAlign="Center" />
                        </asp:ButtonField>
                    </Columns>
                </asp:GridView>
            </td>
            <td>
                &nbsp;</td>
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
</asp:Content>

