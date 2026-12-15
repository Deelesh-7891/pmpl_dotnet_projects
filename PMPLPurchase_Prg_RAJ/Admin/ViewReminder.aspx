<%@ Page Language="C#" MasterPageFile="~/Admin/AdminPage.master" AutoEventWireup="true" CodeFile="ViewReminder.aspx.cs" Inherits="Admin_ViewReminder" Title="View Reminder" %>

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
                <asp:HyperLink ID="hln_NewReminder" runat="server" ForeColor="#CC0000" 
                    NavigateUrl="~/Admin/Reminder.aspx?mode=N">New Reminder</asp:HyperLink>
                    </td>
        </tr>
        <tr>
            <td>            
                <table style="width:100%; border-color:#CEE3F6; border-width:2px; border-style:solid" class="text-font">
                    <tr>
                        <td align="left" height="20px" bgcolor="#D8D8D8"><strong>Reminder Details</strong></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <asp:GridView ID="gv_Reminder" SkinID="NewGrid" runat="server" AutoGenerateColumns="False" 
                    Width="100%"  DataKeyNames="RMID" 
                    onpageindexchanging="gv_Reminder_PageIndexChanging" 
                    onrowcreated="gv_Reminder_RowCreated" onrowdatabound="gv_Reminder_RowDataBound" 
                    onrowdeleting="gv_Reminder_RowDeleting" onsorting="gv_Reminder_Sorting" 
                    AllowPaging="True" AllowSorting="True" PageSize="25">
                    <Columns>
                        <asp:BoundField HeaderText="Sno" />
                        <asp:BoundField DataField="RMID" HeaderText="RMID" />
                        <asp:HyperLinkField DataNavigateUrlFields="RMID" 
                            DataNavigateUrlFormatString="Reminder.aspx?mode=E&amp;rid={0}" 
                            DataTextField="ReminderName" HeaderText="ReminderName" 
                            SortExpression="ReminderName" />
                        <asp:BoundField DataField="ReminderDesc" HeaderText="Description" 
                            SortExpression="ReminderDesc" />
                        <asp:BoundField DataField="ReminderDate" HeaderText="Reminder Date" />
                        <asp:ButtonField CommandName="Delete" Text="Delete" />
                    </Columns>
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

