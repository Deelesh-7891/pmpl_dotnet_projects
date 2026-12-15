<%@ Page Language="C#" MasterPageFile="~/Admin/AdminPage.master" AutoEventWireup="true" CodeFile="ViewGRPO.aspx.cs" Inherits="Admin_ViewGRPO" Title="View GRPO" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<%--<asp:Content ID="Content2" ContentPlaceHolderID="cphAdminLeft" Runat="Server">
</asp:Content>--%>
<asp:Content ID="Content3" ContentPlaceHolderID="cphAdmin" Runat="Server">
<asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
        <div id="Div1" runat="server">
            <table  width="100%" class="text-font" bgcolor="#E8E8E8">
                <tr>
                    <td align="left" colspan="2" class="td-bg">
                        GRPO List</td>
                </tr>
                <tr>
                    <td align="left" colspan="2">
                        &nbsp;</td>
                </tr>
                <tr>
                    <td>
                        &nbsp;</td>
                    <td>
                        <asp:Label ID="lbl_Msg" runat="server" SkinID="RedLableSkin"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left" colspan="2">
                        <asp:LinkButton ID="lbtn_NewGRPO" runat="server" CssClass="lnkSubmit" 
                             Width="90px" onclick="lbtn_NewGRPO_Click">New GRPO</asp:LinkButton>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:GridView ID="gdv_GRPOList" runat="server" AutoGenerateColumns="False" 
                            Width="100%" onrowdatabound="gdv_GRPOList_RowDataBound" 
                            AllowSorting="True" onsorting="gdv_GRPOList_Sorting" 
                            onrowcreated="gdv_GRPOList_RowCreated" AllowPaging="True" 
                            onpageindexchanging="gdv_GRPOList_PageIndexChanging" PageSize="25">
                            <Columns>
                                <asp:BoundField HeaderText="Sl No" />
                                <asp:TemplateField HeaderText="GRPONo" SortExpression="GRPONo">
                                    <ItemTemplate>
                                        <asp:HyperLink ID="hlnk_GRPONo"  runat="server"  Text='<%# Eval("GRPONo") %>' 
                                            ForeColor="Blue"></asp:HyperLink>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Left" />
                                </asp:TemplateField>
                                <asp:BoundField DataField="VendorCode" HeaderText="Vendor Code" 
                                    SortExpression="VendorCode" />
                                <asp:BoundField DataField="VendorName" HeaderText="Vendor Name" 
                                    SortExpression="VendorName" />
                                <asp:BoundField DataField="LocID" HeaderText="LocID" 
                                    SortExpression="LocID" />
                                <asp:BoundField DataField="LocName" HeaderText="Location" 
                                    SortExpression="LocName" />
                                <asp:BoundField DataField="GRPOStatus" HeaderText="GRPO Status" 
                                    SortExpression="GRPOStatus" />
                                <asp:BoundField DataField="CreatedOn" HeaderText="CreatedOn" 
                                    SortExpression="CreatedOn" />
                            </Columns>
                        </asp:GridView>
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
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

