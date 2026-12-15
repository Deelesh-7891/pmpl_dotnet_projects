<%@ Page Title="Change Hardware" Language="C#" MasterPageFile="~/Admin/AdminPage.master" AutoEventWireup="true" CodeFile="ChangeHardware.aspx.cs" Inherits="Admin_ChangeHardware" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<script type="text/javascript">
function SelectAll(id)
      {
       var frm = document.forms[0];
            
            for (i=0;i<frm.elements.length;i++)
            {
                if (frm.elements[i].type == "checkbox")
                {
           frm.elements[i].checked = document.getElementById(id).checked;
                }
            }
        }
</script>
</asp:Content>
<%--<asp:Content ID="Content2" ContentPlaceHolderID="cphAdminLeft" Runat="Server">
</asp:Content>--%>
<asp:Content ID="Content3" ContentPlaceHolderID="cphAdmin" Runat="Server">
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
                                ImageUrl="~/Admin/Admin_images/system.jpg" />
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
                            <asp:GridView ID="gv_Hw" runat="server" AutoGenerateColumns="False" 
                                Width="100%" onrowdatabound="gv_Hw_RowDataBound" SkinID="NewGrid">
                                <Columns>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="chk_hw" runat="server" />
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chk_hw" runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="SysHwID" HeaderText="SysHwID" />
                                    <asp:BoundField DataField="SystemID" HeaderText="SystemID" />
                                    <asp:BoundField DataField="ItemCode" HeaderText="ItemCode" />
                                    <asp:BoundField DataField="ItemName" HeaderText="ItemName" />
                                    <asp:BoundField DataField="ItemGroup" HeaderText="ItemGroup" />
                                    <asp:BoundField DataField="ManageBySerNo" HeaderText="Serial Manage" />
                                    <asp:BoundField DataField="UsedQuantity" HeaderText="Quantity" />
                                    <asp:BoundField DataField="SerialNum" HeaderText="SerialNum" />
                                    <asp:BoundField DataField="ModelNo" HeaderText="ModelNo" />
                                    <asp:BoundField DataField="ConfigDetail" HeaderText="ConfigDetail" />
                                </Columns>
                            </asp:GridView>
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
                <asp:Label ID="lbl_Msg" runat="server"></asp:Label>
                        </td>
        </tr>
        <tr>
            <td align="center" height="40px" bgcolor="#D8D8D8" colspan="2">
                        <asp:LinkButton ID="lbtn_scrap" runat="server" BorderStyle="None" 
                            CssClass="lnkSubmit" onclick="lbtn_scrap_Click">Scrap </asp:LinkButton>
                        &nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:LinkButton ID="lbtn_remove" runat="server" BorderStyle="None" 
                            CssClass="lnkSubmit" onclick="lbtn_remove_Click">Remove</asp:LinkButton>
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:LinkButton ID="lbtn_scrap_back" runat="server" BorderStyle="None" 
                            CssClass="lnkSubmit" onclick="lbtn_scrap_back_Click">Retreive</asp:LinkButton>
                        &nbsp; &nbsp;&nbsp;
                        <asp:LinkButton ID="lbtn_close" runat="server" BorderStyle="None" 
                            CssClass="lnkSubmit" onclick="lbtn_close_Click">Close</asp:LinkButton>
                        </td>
        </tr>
        <tr>
            <td></td>
            <td></td>
        </tr>
    </table>
</div>
</asp:Content>

