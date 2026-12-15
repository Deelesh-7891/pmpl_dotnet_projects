<%@ Page Language="C#" MasterPageFile="~/Admin/AdminPage.master" AutoEventWireup="true" CodeFile="RequsetHistory.aspx.cs" Inherits="Admin_RequsetHistory" Title="Request History" %>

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
                <asp:GridView ID="gv_SysReq" runat="server" AutoGenerateColumns="False" 
                    Width="100%" SkinID="NewGrid" onrowdatabound="gv_SysReq_RowDataBound">
                    <Columns>
                        <asp:BoundField HeaderText="Sno" />
                        <asp:BoundField DataField="SRID" HeaderText="Service ID" />
                        <asp:BoundField DataField="SRSubject" HeaderText="Subject" />
                        <asp:BoundField DataField="SRDesc" HeaderText="Description" />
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

