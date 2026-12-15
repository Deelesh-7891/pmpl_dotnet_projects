<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ItemDetails.aspx.cs" Inherits="Admin_ItemDetails" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="../Css/Utility.css" rel="stylesheet" type="text/css" />
<title>Item Details</title>   
</head>
<body>
    <form id="form1" runat="server">
        <div runat="server" id="divmain">
        <table bgcolor="#E8E8E8" align="center" width="100%">
            <tr>
                <td align="center" colspan="4" bgcolor="#336699" class="tblBorder">
                    Item Detail</td>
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
                <td align="right" width="22%">
                    Inventry No:</td>
                <td align="left" width="25%">
                    <asp:Label ID="lbl_InvNo" runat="server" SkinID="BlueLableSkin"></asp:Label>
                </td>
                <td align="right" width="22%">
                    Inventory Date:</td>
                <td align="left">
                    <asp:Label ID="lbl_InvDate" runat="server" SkinID="BlueLableSkin"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="right" width="20%">
                    Item Name:</td>
                <td align="left" width="15%">
                    <asp:Label ID="lbl_ItemName" runat="server" SkinID="BlueLableSkin"></asp:Label>
                </td>
                <td align="right" width="20%">
                    Manage By:</td>
                <td align="left">
                    <asp:CheckBox ID="chk_SerialNo" runat="server" Font-Bold="True" 
                        ForeColor="#719DDB" Text="Serial No" />
                </td>
            </tr>
            <tr>
                <td align="right">
                    ItemCode:</td>
                <td align="left">
                    <asp:Label ID="lbl_ItemCode" runat="server" SkinID="BlueLableSkin"></asp:Label>
                </td>
                <td align="right">
                    Item Quantity:</td>
                <td align="left">
                    <asp:Label ID="lbl_Quantity" runat="server" SkinID="BlueLableSkin"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="right">
                    Item Group:</td>
                <td align="left">
                    <asp:Label ID="lbl_ItemGroup" runat="server" SkinID="BlueLableSkin"></asp:Label>
                </td>
                <td align="right">
                    Item Status:</td>
                <td align="left">
                    <asp:Label ID="lbl_Status" runat="server" SkinID="BlueLableSkin"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="right">
                    Location:</td>
                <td align="left">
                    <asp:Label ID="lbl_Location" runat="server" SkinID="BlueLableSkin"></asp:Label>
                </td>
                <td align="right">
                    Store/Warehouse:</td>
                <td align="left">
                    <asp:Label ID="lbl_Store" runat="server" SkinID="BlueLableSkin"></asp:Label>
                </td>
            </tr>
            <tr>
                <td align="right">
                </td>
                <td align="left">
                    &nbsp;</td>
                <td align="right">
                    &nbsp;</td>
                <td align="left">
                    &nbsp;</td>
            </tr>
            <tr>
                <td id="tdMsg" runat = "server" align="center" colspan="4" style="color:Red;font-weight:bold"></td>
            </tr>
            <tr>
                <td colspan="4"  align="center">
                        <asp:GridView ID="gv_Inventory" runat="server" AutoGenerateColumns="False" 
                            onrowdatabound="gv_Inventory_RowDataBound" 
                            EmptyDataText="No Record was found">
                            <Columns>
                                <asp:BoundField HeaderText="Sl No" />
                                <asp:BoundField DataField="SerialNum" HeaderText="Serial No" />
                                <asp:BoundField DataField="MfrSerialNum" HeaderText="Item No" />
                                <asp:BoundField DataField="MfrDate" HeaderText="Mfr Date" />
                                <asp:BoundField DataField="MfrWarantyStartDt" 
                                    HeaderText="Mfr Warranty Start Date" />
                                <asp:BoundField DataField="MfrWarantyEndDt" 
                                    HeaderText="Mfr Warranty End Date" />
                                <asp:BoundField DataField="Manufacturer" HeaderText="Manufacturer" />
                                <asp:BoundField DataField="MakeType" HeaderText="Product No" />
                                <asp:BoundField DataField="RefGRPONo" HeaderText="Ref GRPO No" />
                                <asp:BoundField DataField="PurchaseDate" HeaderText="Purchase Date" />
                                <asp:BoundField DataField="InvoiceNo" HeaderText="Invoice No" />
                                <asp:BoundField DataField="Invoicedate" HeaderText="Invoice Date" />
                                <asp:BoundField DataField="ItemStatus" HeaderText="Status" />
                                <asp:BoundField DataField="ModelNo" HeaderText="Model No" />
                                <asp:BoundField DataField="ConfigDetail" HeaderText="Config Detail" />
                            </Columns>
                            <FooterStyle HorizontalAlign="Left" />
                        </asp:GridView>
                </td>
            </tr>
            <tr>
                <td>
                    </td>
                <td>
                    </td>
                <td>
                    </td>
                <td>
                    </td>
            </tr>
        </table>
        </div>
    </form>
</body>
</html>
