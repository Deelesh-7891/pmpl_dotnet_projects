<%@ Page Language="C#" MasterPageFile="~/Admin/AdminPage.master" AutoEventWireup="true" CodeFile="ViewScheduleLeave.aspx.cs" Inherits="Admin_ViewScheduleLeave" Title="View ScheduleLeave" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<%--<asp:Content ID="Content2" ContentPlaceHolderID="cphAdminLeft" Runat="Server">
</asp:Content>--%>
<asp:Content ID="Content3" ContentPlaceHolderID="cphAdmin" Runat="Server">
    <asp:UpdatePanel ID="upd1" runat="server">
<ContentTemplate>
    <div>
    <table style="width:100%;" class="text-font">
        <tr>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td>
                <asp:HyperLink ID="hln_NewLeave" runat="server" ForeColor="#CC0000" 
                    NavigateUrl="~/Admin/ScheduleLeave.aspx?mode=N">New Leave</asp:HyperLink>
                    </td>
        </tr>
        <tr>
            <td>            
                <table style="width:100%; border-color:#CEE3F6; border-width:2px; border-style:solid" class="text-font">
                    <tr>
                        <td align="left" height="20px" bgcolor="#D8D8D8"><strong>Leave Details</strong></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <asp:GridView ID="gv_Leave" SkinID="NewGrid" runat="server" AutoGenerateColumns="False" 
                    Width="100%"  DataKeyNames="LSID" 
                    onpageindexchanging="gv_Leave_PageIndexChanging" 
                    onrowcreated="gv_Leave_RowCreated" onrowdatabound="gv_Leave_RowDataBound" 
                    onrowdeleting="gv_Leave_RowDeleting" onsorting="gv_Leave_Sorting" 
                    AllowPaging="True" AllowSorting="True" PageSize="25">
                    <Columns>
                        <asp:BoundField HeaderText="Sno" />
                        <asp:BoundField DataField="LSID" HeaderText="LSID" />
                        <asp:HyperLinkField DataNavigateUrlFields="LSID" 
                            DataNavigateUrlFormatString="ScheduleLeave.aspx?mode=E&amp;lid={0}" 
                            DataTextField="EmpName" HeaderText="Technitian" 
                            SortExpression="EmpName" />
                        <asp:BoundField DataField="TechnicianID" HeaderText="TechnicianID" />
                        <asp:BoundField DataField="LeaveType" HeaderText="Leave Type" 
                            SortExpression="LeaveType" />
                        <asp:BoundField DataField="FromDate" HeaderText="Date From" />
                        <asp:BoundField DataField="ToDate" HeaderText="Date To" />
                        <asp:ButtonField CommandName="Delete" Text="Delete" />
                    </Columns>
                    <PagerStyle HorizontalAlign="Center" VerticalAlign="Top" />
                </asp:GridView>
            </td>
        </tr>
        <tr>
            <td align="center">
                        <asp:Label ID="lbl_Msg" runat="server"></asp:Label>
                    </td>
        </tr>
        <tr>
            <td align="center">
                &nbsp;</td>
        </tr>
    </table>
</div>
</ContentTemplate>
</asp:UpdatePanel>
</asp:Content>

