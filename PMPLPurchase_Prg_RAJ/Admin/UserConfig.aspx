<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/AdminPage.master" AutoEventWireup="true" CodeFile="UserConfig.aspx.cs" Inherits="Admin_UserConfig" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<%--<asp:Content ID="Content2" ContentPlaceHolderID="cphAdminLeft" Runat="Server">
</asp:Content>--%>
<asp:Content ID="Content3" ContentPlaceHolderID="cphAdmin" Runat="Server">
<div>
    <table style="width:100%; border-color:#CEE3F6; border-width:2px; border-style:solid" class="text-font">
        <tr>
            <td height="20px" align="left" bgcolor="#A9D0F5"><strong>Configuration Details</strong></td>
        </tr>
        <tr>
            <td>
                <asp:GridView ID="gv_SysConfig" runat="server" AutoGenerateColumns="False" 
                    Width="100%" SkinID="NewGrid" onrowdatabound="gv_SysConfig_RowDataBound">
                    <Columns>
                        <asp:BoundField HeaderText="Sno" />
                        <asp:BoundField DataField="SystemID" HeaderText="System ID" />  <asp:BoundField DataField="EmpName" HeaderText="Allocated To" />
                        <asp:BoundField DataField="SystemName" HeaderText="System Name" />
                        <asp:BoundField DataField="TypeDesc" HeaderText="System Type" />
                       
                        <asp:BoundField DataField="SystemConfig" HeaderText="Cofiguration Details" />
 
                   
                    </Columns>
                </asp:GridView>
            </td>
        </tr>
        <tr>
            <td align="center">
                <asp:Label ID="lbl_Msg" runat="server"></asp:Label>
                        </td>
        </tr>
    </table>
</div>
</asp:Content>

