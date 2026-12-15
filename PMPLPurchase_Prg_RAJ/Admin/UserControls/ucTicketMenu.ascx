<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ucTicketMenu.ascx.cs" Inherits="Admin_UserControls_ucTicketMenu" %>

<table style="width:190px;">
    <tr>
        <td width="100%">
            <asp:TreeView ID="trv_Request" runat="server" Width="100%">
                <HoverNodeStyle BackColor="#9966FF" ForeColor="White" Width="100%" />
                <Nodes>
                    <asp:TreeNode NavigateUrl="~/Admin/ServiceReq.aspx" Text="New Request" 
                        Value="New Request"></asp:TreeNode>
                    <asp:TreeNode NavigateUrl="~/Admin/ViewSvcReq.aspx?req=my" Text="My Requests" 
                        Value="My Requests"></asp:TreeNode>
                    <asp:TreeNode NavigateUrl="~/Admin/ViewSvcReq.aspx?req=all" Text="All Requests" 
                        Value="All Requests"></asp:TreeNode>
                    <asp:TreeNode Text="My Tasks" 
                        Value="My Tasks"></asp:TreeNode>
                    <asp:TreeNode Text="All Tasks" Value="All Tasks"></asp:TreeNode>
                </Nodes>
                <NodeStyle Width="100%" />
            </asp:TreeView>
        </td>
    </tr>
    </table>
