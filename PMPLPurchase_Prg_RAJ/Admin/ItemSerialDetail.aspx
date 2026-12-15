<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ItemSerialDetail.aspx.cs" Inherits="Admin_ItemSerialDetail" Title="Item Details" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="Admin_Css/ItemSerial.css" rel="stylesheet" type="text/css" />
    <%--<link href="Admin_Css/Admin_Css.css" rel="stylesheet" type="text/css" />--%>
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="srt1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="upd1" runat="server"><ContentTemplate>
    <div>
    
        <table style="width:100%; border-color:#CEE3F6; border-width:2px; border-style:solid">
            <tr>
                <td>
                    &nbsp;</td>
            </tr>
            <tr>
                <td>
                    <asp:Repeater ID="Repeater1" runat="server">
                    <HeaderTemplate>
                        <table id="toptable" style="width:100%; border-style:outset; border-color:Black; border-width:1px;" class="text-font">
                        <tr><td colspan="2" align="center" height="20px" bgcolor="#BDBDBD"><strong>Item Details</strong></td></tr>
                        <tr><td></td><td></td></tr>                        
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td colspan="2">
                                <table id="lvtop" style="width:100%; background-color:#ECE0F8" class="text-font">
                                    <tr>
                                        <td align="right">Item Code: </td><td align="left"><%#DataBinder.Eval(Container.DataItem,"ItemCode")%></td>
                                        <td align="right">Item Name: </td><td align="left"><%#DataBinder.Eval(Container.DataItem,"ItemName")%></td>
                                        <td align="right">Item Group: </td><td align="left"><%#DataBinder.Eval(Container.DataItem,"ItemGroup")%></td>
                                    </tr>                                    
                                    <tr>
                                        <td align="right">Serial Manage: </td><td align="left"><%#DataBinder.Eval(Container.DataItem, "ManageBySerNo")%></td>
                                        <td align="right"></td><td align="left"></td>
                                        <td align="right"></td><td align="left"></td>
                                    </tr>
                                     <tr>
                                        <td colspan="6" width="1px" bgcolor="#000000"></td>
                                    </tr>
                                    <tr><td colspan="6"></td></tr>
                                     <tr>
                                        <td align="right">SerialNum: </td><td align="left"><%#DataBinder.Eval(Container.DataItem, "SerialNum")%></td>
                                        <td align="right">MfrSerialNum: </td><td align="left"><%#DataBinder.Eval(Container.DataItem, "MfrSerialNum")%></td>
                                        <td align="right">MfrDate: </td><td align="left"><%#DataBinder.Eval(Container.DataItem, "MfrDate")%></td>
                                    </tr>
                                    <tr>
                                        <td align="right"></td><td align="left"></td>
                                        <td align="right"></td><td align="left"></td>
                                        <td align="right"></td><td align="left"></td>
                                    </tr>
                                    <tr>
                                        <td align="right"></td><td align="left"></td>
                                        <td align="right"></td><td align="left"></td>
                                        <td align="right"></td><td align="left"></td>
                                    </tr>
                                    <tr>
                                        <td align="right">ExpireDate: </td><td align="left"><%#DataBinder.Eval(Container.DataItem, "ExpireDate")%></td>
                                        <td align="right">MfrWarantyStartDt: </td><td align="left"><%#DataBinder.Eval(Container.DataItem, "MfrWarantyStartDt")%></td>
                                        <td align="right">MfrWarantyEndDt: </td><td align="left"><%#DataBinder.Eval(Container.DataItem, "MfrWarantyEndDt")%></td>
                                    </tr>
                                    <tr>
                                        <td align="right"></td><td align="left"></td>
                                        <td align="right"></td><td align="left"></td>
                                        <td align="right"></td><td align="left"></td>
                                    </tr>
                                    <tr>
                                        <td align="right"></td><td align="left"></td>
                                        <td align="right"></td><td align="left"></td>
                                        <td align="right"></td><td align="left"></td>
                                    </tr>
                                    <tr>
                                        <td align="right">Manufacturer: </td><td align="left"><%#DataBinder.Eval(Container.DataItem, "Manufacturer")%></td>
                                        <td align="right">MakeType: </td><td align="left"><%#DataBinder.Eval(Container.DataItem, "MakeType")%></td>
                                        <td align="right">PurchaseDate: </td><td align="left"><%#DataBinder.Eval(Container.DataItem, "PurchaseDate")%></td>
                                    </tr>
                                    <tr>
                                        <td align="right"></td><td align="left"></td>
                                        <td align="right"></td><td align="left"></td>
                                        <td align="right"></td><td align="left"></td>
                                    </tr>
                                    <tr>
                                        <td align="right"></td><td align="left"></td>
                                        <td align="right"></td><td align="left"></td>
                                        <td align="right"></td><td align="left"></td>
                                    </tr>
                                    <tr>
                                        <td align="right">InvoiceNo: </td><td align="left"><%#DataBinder.Eval(Container.DataItem, "InvoiceNo")%></td>
                                        <td align="right">Invoicedate: </td><td align="left"><%#DataBinder.Eval(Container.DataItem, "Invoicedate")%></td>
                                        <td align="right">Remarks: </td><td align="left"><%#DataBinder.Eval(Container.DataItem, "Remarks")%></td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr><td></td><td></td></tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </FooterTemplate>
                    </asp:Repeater>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;</td>
            </tr>
        </table>
    
    </div>
    </ContentTemplate></asp:UpdatePanel>
    </form>
</body>
</html>
