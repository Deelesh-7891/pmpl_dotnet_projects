<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ucAssetMenu.ascx.cs" Inherits="Admin_UserControls_ucAssetMenu" %>

<table style="width:190px;">
    <tr>
        <td width="100%">
            <asp:TreeView ID="trv_Request" runat="server" Width="100%">
                <HoverNodeStyle BackColor="#9966FF" ForeColor="White" Width="100%" />
                <Nodes>
                    <asp:TreeNode NavigateUrl="~/Admin/ViewPo.aspx" Text="Purchase Order" 
                        Value="Purchase Order"></asp:TreeNode>
                    <asp:TreeNode NavigateUrl="~/Admin/GRPO.aspx" Text="Goods Received PO" 
                        Value="Goods Received PO"></asp:TreeNode>
                    <asp:TreeNode Text="Inventory" 
                        Value="Inventory" NavigateUrl="~/Admin/ViewItems.aspx"></asp:TreeNode>
                    <asp:TreeNode Text="Inventory Transfer" Value="Inventory Transfer" 
                        NavigateUrl="~/Admin/InventoryTransfer.aspx">
                    </asp:TreeNode>
                    <asp:TreeNode Text="Software Asset" Value="Software Asset" 
                        NavigateUrl="~/Admin/ViewSwDetails.aspx">
                    </asp:TreeNode>
                    <asp:TreeNode NavigateUrl="~/Admin/Masters/ItemGroupMaster.aspx" 
                        Text="Item Group" Value="Item Group"></asp:TreeNode>
                    <asp:TreeNode NavigateUrl="~/Admin/Masters/ItemMaster.aspx" Text="Item Master" 
                        Value="Item Master"></asp:TreeNode>
                    <asp:TreeNode NavigateUrl="~/Admin/Masters/Store.aspx" Text="Store Master" 
                        Value="Store Master"></asp:TreeNode>
                </Nodes>
                <NodeStyle Width="100%" />
            </asp:TreeView>
        </td>
    </tr>
</table>