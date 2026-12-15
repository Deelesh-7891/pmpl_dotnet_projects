<%@ Page Language="C#" MasterPageFile="~/Admin/AdminPage.master" AutoEventWireup="true" CodeFile="ViewPo.aspx.cs" Inherits="Admin_ViewPo" Title=" View Purchase Order" %>
<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="cc1" %>
<%--<%@ Register Src="~/Admin/UserControls/ucAssetMenu.ascx" TagPrefix="my" TagName="uc" %>--%>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <link media="screen" href="../Css/dhtmlcalendar.css" rel="stylesheet" />  
    <script src="../js/dhtmlcalendar.js" type="text/javascript"></script>
    <script src="../js/calendar.js" type="text/javascript"></script> 
    <link href="../Css/Utility.css" rel="stylesheet" type="text/css" />
    <script src="../js/JS_Utility.js" type="text/javascript"></script>
    
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphAdmin" Runat="Server">
    <asp:UpdatePanel runat="server">
        <ContentTemplate>
        <div runat="server">
            <table  width=100% class="text-font" bgcolor="#E8E8E8">
                <tr>
                    <td align="left" colspan="2">
                        &nbsp;</td>
                </tr>
                <tr>
                    <td align="left" colspan="2" class="td-bg">
                        &nbsp; Purchase Order Details</td>
                </tr>
                <tr>
                    <td align="left" colspan="2">
                        &nbsp;</td>
                </tr>
                <tr>
                    <td align="right">
                        PONo:</td>
                    <td>
                        <asp:TextBox ID="txt_PONo" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td align="right">
                        PO Status:</td>
                    <td>
                        <asp:DropDownList ID="ddl_Status" runat="server">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td align="right">
                        Location:</td>
                    <td>
                        <asp:DropDownList ID="ddl_Location" runat="server">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td align="right">
                        Delivery Date From:</td>
                    <td>
                        <asp:TextBox ID="txt_FromDate" runat="server"></asp:TextBox>
                        <img ID="img_DateFrom" runat="server" alt="" src="~/images/Calendar1.jpg" />&nbsp;&nbsp;&nbsp; 
                        To:<asp:TextBox ID="txt_ToDate" runat="server"></asp:TextBox><img ID="img_DateTo" runat="server" alt="" src="~/images/Calendar1.jpg" /></td>
                </tr>
                <tr>
                    <td align="right">
                        Vendor Name:</td>
                    <td>
                        <asp:TextBox ID="txt_VendName" runat="server" AutoPostBack="True" 
                            MaxLength="50" ontextchanged="txt_VendName_TextChanged" Width="150px"></asp:TextBox>
                        <cc1:AutoCompleteExtender ID="txt_VendName_AutoCompleteExtender" runat="server" 
                            CompletionInterval="50" CompletionListHighlightedItemCssClass="HighlightRow" 
                            CompletionListItemCssClass="AutoSearchItem" DelimiterCharacters="" 
                            Enabled="True" FirstRowSelected="True" MinimumPrefixLength="1" 
                            ServiceMethod="GetVendorName" ServicePath="~/wsHelpDesk.asmx" 
                            TargetControlID="txt_VendName">
                        </cc1:AutoCompleteExtender>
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
                        <asp:LinkButton ID="lbtn_Go" runat="server" CssClass="lnkSubmit" 
                            onclick="lbtn_Go_Click" Width="60px">GO</asp:LinkButton>
                    </td>
                </tr>
                <tr>
                    <td>
                        </td>
                    <td>
                        <asp:Label ID="lbl_Msg" runat="server" SkinID="RedLableSkin"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left" colspan="2">
                        <asp:LinkButton ID="lbtn_NewPo" runat="server" CssClass="lnkSubmit" 
                            onclick="lbtn_NewPo_Click" Width="60px">New PO</asp:LinkButton>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:GridView ID="gdv_PoList" runat="server" AutoGenerateColumns="False" 
                            Width="100%" onrowdatabound="gdv_PoList_RowDataBound" 
                            onselectedindexchanged="gdv_PoList_SelectedIndexChanged" 
                            AllowSorting="True" onsorting="gdv_PoList_Sorting" AllowPaging="True" 
                            onpageindexchanging="gdv_PoList_PageIndexChanging1" 
                            onrowcreated="gdv_PoList_RowCreated" PageSize="20">
                            <Columns>

                                <asp:BoundField HeaderText="Sr.No" />

                                <asp:BoundField DataField="PoID" HeaderText="PoID" SortExpression="PoID" />
                                 
                                  <asp:TemplateField HeaderText="PONo" SortExpression="PONo">
                                    <ItemTemplate>
                                        <asp:HyperLink ID="hlnk_PONo"  runat="server"  Text='<%# Eval("PONo") %>' 
                                            ForeColor="Blue"></asp:HyperLink>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Left" />
                                </asp:TemplateField> 
                                <asp:BoundField DataField="PostingDate" HeaderText="Posted Date" 
                                    SortExpression="PostingDate" />
                                <asp:BoundField DataField="DeliveryDate" HeaderText="Delivery Date" 
                                    SortExpression="DeliveryDate" />
                                <asp:BoundField DataField="DocDate" HeaderText="Document Date" 
                                    SortExpression="DocDate" />
                                <asp:BoundField DataField="POStatus" HeaderText="POStatus" 
                                    SortExpression="POStatus" />
                                <asp:BoundField DataField="VendorCode" HeaderText="Vendor Code" 
                                    SortExpression="VendorCode" />
                                <asp:BoundField DataField="VendorName" HeaderText="Vendor Name" 
                                    SortExpression="VendorName" />
                                <asp:BoundField DataField="ContactPerson" HeaderText="Contact Person" 
                                    SortExpression="ContactPerson" />
                                <asp:BoundField DataField="Buyer" HeaderText="Buyer" />
                                <asp:ButtonField Text="Edit" CommandName="Select" />
                                <asp:BoundField DataField="PONo" HeaderText="PONo" />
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