<%@ Page Language="C#" MasterPageFile="~/Admin/AdminPage.master" AutoEventWireup="true" CodeFile="ViewSchedule.aspx.cs" Inherits="Admin_ViewSchedule" Title="View Schedule" %>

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
                <asp:HyperLink ID="hln_NewSchedule" runat="server" 
                    NavigateUrl="~/Admin/ScheduleTask.aspx?mode=N" CssClass="lnkSubmit" 
                    Width="110px">New Schedule</asp:HyperLink>
                    </td>
        </tr>
        <tr>
            <td>            
                <table style="width:100%; border-color:#CEE3F6; border-width:2px; border-style:solid" class="text-font">
                    <tr>
                        <td align="left" height="20px" bgcolor="#D8D8D8"><strong>Schedule Details</strong></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <asp:GridView ID="gv_Schedule" SkinID="NewGrid" runat="server" AutoGenerateColumns="False" 
                    Width="100%"  DataKeyNames="TaskID" onrowcreated="gv_Schedule_RowCreated" 
                    onrowdatabound="gv_Schedule_RowDataBound" 
                    onrowdeleting="gv_Schedule_RowDeleting" 
                    onsorting="gv_Schedule_Sorting" AllowPaging="True" AllowSorting="True" 
                    onpageindexchanging="gv_Schedule_PageIndexChanging">
                    <Columns>
                        <asp:BoundField HeaderText="Sno" />
                        <asp:BoundField DataField="TaskID" HeaderText="TaskID" />
                        <asp:HyperLinkField DataNavigateUrlFields="TaskID" 
                            DataNavigateUrlFormatString="ScheduleTask.aspx?mode=E&amp;scd={0}" 
                            DataTextField="TaskTitle" HeaderText="Task Title" 
                            SortExpression="TaskTitle" />
                        <asp:BoundField DataField="TaskDesc" HeaderText="TaskDesc" />
                        <asp:BoundField DataField="SchStrtDate" HeaderText="Schedule Start" />
                        <asp:BoundField DataField="SchEndDate" HeaderText="Schedule End" />
                        <asp:BoundField DataField="TechnicianID" HeaderText="TechnicianID" />
                        <asp:BoundField DataField="EmpName" HeaderText="Technitian" />
                        <asp:BoundField DataField="SchStatus" HeaderText="Status" />
                        <asp:ButtonField CommandName="Delete" Text="Delete" />
                    </Columns>
                    <PagerStyle HorizontalAlign="Center" VerticalAlign="Middle" />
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

