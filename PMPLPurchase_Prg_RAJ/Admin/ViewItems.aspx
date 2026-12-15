<%@ Page Language="C#" MasterPageFile="~/Admin/AdminPage.master" AutoEventWireup="true" CodeFile="ViewItems.aspx.cs" Inherits="Admin_ViewInv" Title="Inventory Items" %>
<%--<%@ Register Src="~/Admin/UserControls/ucAssetMenu.ascx" TagPrefix="my" TagName="uc" %>--%>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <link media="screen" href="../Css/dhtmlcalendar.css" rel="stylesheet" />  
    <script src="../js/dhtmlcalendar.js" type="text/javascript"></script>
    <script src="../js/calendar.js" type="text/javascript"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphAdmin" Runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
        <div id="Div1" runat="server">
            <table  width="100%" class="text-font" bgcolor="#E8E8E8">
                <tr>
                    <td align="left" colspan="2" class="td-bg">
                        &nbsp; Inventrory&nbsp; Items</td>
                </tr>
                <tr>
                    <td align="left" colspan="2">
                        &nbsp;</td>
                </tr>
                <tr>
                    <td align="right">
                        Location:</td>
                    <td>
                        <asp:DropDownList ID="ddl_Location" runat="server" 
                            onselectedindexchanged="ddl_Location_SelectedIndexChanged" 
                            AutoPostBack="True">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td align="right">
                        Store:</td>
                    <td>
                        <asp:DropDownList ID="ddl_Store" runat="server">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr id="hideinvno" runat="server">
                    <td align="right">
                        InvNo:</td>
                    <td>
                        <asp:TextBox ID="txt_InvNo" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        &nbsp;</td>
                    <td>
                        <asp:LinkButton ID="lbtn_Go" runat="server" CssClass="lnkSubmit" 
                            onclick="lbtn_Go_Click" Width="60px">GO</asp:LinkButton>
                    </td>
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
                        <asp:LinkButton ID="lbtn_NewItem" runat="server" CssClass="lnkSubmit" 
                            onclick="lbtn_NewItem_Click" Width="90px">New Item</asp:LinkButton>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:GridView ID="gdv_InvList" runat="server" AutoGenerateColumns="False" 
                            Width="100%" onrowdatabound="gdv_InvList_RowDataBound" 
                            onselectedindexchanged="gdv_InvList_SelectedIndexChanged" 
                            AllowSorting="True" onsorting="gdv_InvList_Sorting" AllowPaging="True" 
                            onpageindexchanging="gdv_InvList_PageIndexChanging" PageSize="25" 
                            onrowcreated="gdv_InvList_RowCreated">
                            <Columns>
                                <asp:BoundField HeaderText="Sl No" />
                                <asp:BoundField DataField="InventoryNo" HeaderText="Inventory No" 
                                    SortExpression="InventoryNo" >
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:BoundField>
                                <asp:TemplateField HeaderText="Item Code" SortExpression="ItemCode">
                                    <ItemTemplate>
                                        <asp:HyperLink ID="hlnk_ItemCode" runat="server" Text='<%# Eval("ItemCode") %>' 
                                            ForeColor="Blue"></asp:HyperLink>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:BoundField DataField="ItemName" HeaderText="Item Name" 
                                    SortExpression="ItemName" />
                                <asp:BoundField DataField="ItemGroup" HeaderText="Item Group" 
                                    SortExpression="ItemGroup" />
                                <asp:BoundField DataField="Quantity" HeaderText="Quantity" 
                                    SortExpression="Quantity" />
                                <asp:BoundField DataField="ManageBySerNo" HeaderText="ManageBy Serial No" 
                                    SortExpression="ManageBySerNo" />
                                <asp:BoundField DataField="LocName" HeaderText="Location" />
                                <asp:BoundField DataField="StoreName" HeaderText="Store" 
                                    SortExpression="StoreName" />
                                <asp:BoundField DataField="ItemStatus" HeaderText="Status" 
                                    SortExpression="ItemStatus" />
                                <asp:BoundField DataField="CreatedOn" HeaderText="Created On" 
                                    SortExpression="CreatedOn" />
                                <asp:ButtonField Text="Edit" CommandName="Select" />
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
<%--<asp:Content ID="Content3" ContentPlaceHolderID="cphAdminLeft" Runat="Server">

    <my:uc ID="uc1" runat="server" />

</asp:Content>--%>