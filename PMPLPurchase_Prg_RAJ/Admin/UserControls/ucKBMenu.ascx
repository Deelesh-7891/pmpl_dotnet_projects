<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ucKBMenu.ascx.cs" Inherits="Admin_UserControls_ucKBMenu" %>
<table style="width:190px;">
    <tr>
        <td>
            <asp:TreeView ID="trv_Kb" runat="server" Width="100%">
                <HoverNodeStyle BackColor="#9966FF" ForeColor="White" Width="100%" />
                <Nodes>
                    <asp:TreeNode Text="New Solution" Value="New Solution" 
                        NavigateUrl="~/Admin/Solution.aspx"></asp:TreeNode>
                    <asp:TreeNode Text="View Solution" Value="View Solution" 
                        NavigateUrl="~/Admin/ViewSolution.aspx"></asp:TreeNode>
                </Nodes>
                <NodeStyle Width="100%" />
            </asp:TreeView>
        </td>
    </tr>
</table>
