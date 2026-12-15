<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SysDetail - Copy.aspx.cs" Inherits="Admin_SysDetail" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="Admin_Css/ItemSerial.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
    <div>
    <table style="width:100%; border-color:#CEE3F6; border-width:2px; border-style:solid" class="text-font">
        <tr>
            <td height="20px" align="left" bgcolor="#D8D8D8" colspan="2"><strong><asp:Label ID="lbl_type" runat="server">Scrap Items</asp:Label></strong></td>
        </tr>
        <tr>
            <td colspan="2">
                <table style="width:100%;" class="text-font">
                    <tr>
                        <td valign="top" align="center">
                            <asp:Image ID="Image2" runat="server" 
                                ImageUrl="~/Admin/Admin_images/system1.jpg" />
                        </td>
                        <td valign="top" align="left">
                            <asp:DetailsView ID="Detail_System" runat="server" Height="100px" Width="100%" 
                                AutoGenerateRows="False" BorderStyle="Outset" BackColor="#E0ECF8" BorderColor="Black" BorderWidth="2px">
                                <FieldHeaderStyle  Font-Bold="true" Width="40%" HorizontalAlign="Center" BorderStyle="None"/>
                                <RowStyle  Font-Bold="true" Width="60%" HorizontalAlign="Center" BorderStyle="None"/>                                
                            <Fields>
                                <asp:BoundField DataField="SystemID" HeaderText="SystemID" />
                                <asp:BoundField DataField="SystemName" HeaderText="SystemName" />
                                <asp:BoundField DataField="TypeDesc" HeaderText="SystemType" />
                                <asp:BoundField DataField="Location" HeaderText="Location" />
                                <asp:BoundField DataField="Store" HeaderText="Store" />
                                <asp:BoundField DataField="IsUsed" HeaderText="Assigned Status" />
                                <asp:BoundField DataField="EmpCode" HeaderText="Employee" />
                            </Fields>
                            </asp:DetailsView>
                        </td>
                    </tr>
                    </table>
            </td>
        </tr>
        <tr>
            <td colspan="2">                
                <table style="width:100%; border-color:#CEE3F6; border-width:2px; border-style:solid" class="text-font">
                    <tr>
                        <td height="20px" align="left" bgcolor="#A9D0F5"><strong>Hardware Configuration</strong></td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Repeater ID="Rpt_Line1" runat="server">
                            <HeaderTemplate>
                                <table style="width:100%;" class="text-font_Line1">
                                    <tr bgcolor="#F8E0F7">
                                        <th>Item No</th><th>Item Name</th><th>Serial Manage</th><th>Used Quantity</th><th>Serial Number</th><th>Model No</th><th>Product No</th><th>Configuration</th>
                                    </tr>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <tr>
                                    <td><%#DataBinder.Eval(Container.DataItem, "ItID")%></td>
                                    <td><%#DataBinder.Eval(Container.DataItem, "ItemName")%></td>                                    
                                    <td><%#DataBinder.Eval(Container.DataItem, "ManageBySerNo")%></td>
                                    <td><%#DataBinder.Eval(Container.DataItem, "UsedQuantity")%></td>
                                    <td><%#DataBinder.Eval(Container.DataItem, "SerialNum")%></td>
                                    <td><%#DataBinder.Eval(Container.DataItem, "ModelNo")%></td>
                                    <td><%#DataBinder.Eval(Container.DataItem, "MakeType")%></td>
                                    <td><%#DataBinder.Eval(Container.DataItem, "ConfigDetail")%></td>
                                </tr>
                            </ItemTemplate>
                            <FooterTemplate>
                                </table>
                            </FooterTemplate>
                            </asp:Repeater>
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td align="center" colspan="2">
                &nbsp;</td>
        </tr>
        <tr>
            <td align="center" colspan="2">
                <table style="width:100%; border-color:#CEE3F6; border-width:2px; border-style:solid" class="text-font">
                    <tr>
                        <td height="20px" align="left" bgcolor="#A9D0F5"><strong>Software Configuration</strong></td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Repeater ID="Rpt_Line2" runat="server">
                            <HeaderTemplate>
                                <table style="width:100%;" class="text-font_Line1">
                                    <tr bgcolor="#F8E0F7">
                                        <th>Product ID</th><th>Software name</th><th>Version</th><th>Type</th>
                                    </tr>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <tr>
                                    <td><%#DataBinder.Eval(Container.DataItem, "ProdID")%></td>
                                    <td><%#DataBinder.Eval(Container.DataItem, "ProdName")%></td>
                                    <td><%#DataBinder.Eval(Container.DataItem, "Version")%></td>
                                    <td><%#DataBinder.Eval(Container.DataItem, "SwType")%></td>
                                </tr>
                            </ItemTemplate>
                            <FooterTemplate>
                                </table>
                            </FooterTemplate>
                            </asp:Repeater>
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td></td>
            <td></td>
        </tr>
        <tr>
            <td>
                <asp:Label ID="lbl_Config" runat="server"></asp:Label>
            </td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
    </table>
    </div>
    </form>
</body>
</html>
