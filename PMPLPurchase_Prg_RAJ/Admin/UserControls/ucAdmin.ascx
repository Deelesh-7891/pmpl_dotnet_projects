<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ucAdmin.ascx.cs" Inherits="Admin_UserControls_ucAdmin" %>

<table style="width:190px;">
    <tr>
        <td>
            <asp:TreeView ID="trv_Admin" runat="server" Width="100%">
                <HoverNodeStyle BackColor="#9966FF" ForeColor="White" Width="100%" />
                <Nodes>
                    <asp:TreeNode Text="HelpDesk" Value="HelpDesk">
                        <asp:TreeNode Text="Category" Value="Category" 
                            NavigateUrl="~/Admin/Masters/Category.aspx"></asp:TreeNode>
                        <asp:TreeNode NavigateUrl="~/Admin/Masters/SubCategory.aspx" 
                            Text="Sub Category" Value="Sub Category"></asp:TreeNode>
                        <asp:TreeNode NavigateUrl="~/Admin/Masters/RequestItem.aspx" 
                            Text="Request Item" Value="Request Item"></asp:TreeNode>
                        <asp:TreeNode NavigateUrl="~/Admin/Masters/LevelMaster.aspx" Text="Level" 
                            Value="Level"></asp:TreeNode>
                        <asp:TreeNode NavigateUrl="~/Admin/Masters/ModeMaster.aspx" Text="Mode" 
                            Value="Mode"></asp:TreeNode>
                        <asp:TreeNode Text="Priority" Value="Priority" 
                            NavigateUrl="~/Admin/Masters/PriorityMaster.aspx"></asp:TreeNode>
                        <asp:TreeNode NavigateUrl="~/Admin/Masters/RequestStatus.aspx" 
                            Text="Request Status" Value="Request Status"></asp:TreeNode>
                        <asp:TreeNode NavigateUrl="~/Admin/SLAList.aspx" Text="SLA Details" 
                            Value="SLA Details"></asp:TreeNode>
                    </asp:TreeNode>
                    <asp:TreeNode Text="Organizational Details" Value="Organizational Details" 
                        Expanded="False">
                        <asp:TreeNode NavigateUrl="~/Admin/Masters/LocationMaster.aspx" Text="Location" 
                            Value="Location"></asp:TreeNode>
                        <asp:TreeNode NavigateUrl="~/Admin/Masters/PlantMaster.aspx" Text="Plant" 
                            Value="Plant"></asp:TreeNode>
                        <asp:TreeNode NavigateUrl="~/Admin/Masters/DepartmentMaster.aspx" 
                            Text="Department" Value="Department"></asp:TreeNode>
                        <asp:TreeNode NavigateUrl="~/Admin/HolidaysDetails.aspx" Text="Holidays" 
                            Value="Holidays"></asp:TreeNode>
                        <asp:TreeNode NavigateUrl="~/Admin/WorkingHours.aspx" Text="Working Hours" 
                            Value="Working Hours"></asp:TreeNode>
                    </asp:TreeNode>
                    <asp:TreeNode Text="User Details" Value="User Details" Expanded="False">
                        <asp:TreeNode NavigateUrl="~/Admin/Masters/DesignationMaster.aspx" 
                            Text="Designation" Value="Designation"></asp:TreeNode>
                        <asp:TreeNode NavigateUrl="~/Admin/Masters/RoleMaster.aspx" Text="Role" 
                            Value="Role"></asp:TreeNode>
                        <asp:TreeNode NavigateUrl="~/Admin/Masters/UserMaster.aspx" Text="User" 
                            Value="User"></asp:TreeNode>
                    </asp:TreeNode>
                    <asp:TreeNode NavigateUrl="~/Admin/Masters/SystemType.aspx" Text="System Type" 
                        Value="System Type"></asp:TreeNode>
                    <asp:TreeNode NavigateUrl="~/Admin/SystemDetail.aspx?sid=0" Text="Create System" 
                        Value="Create System"></asp:TreeNode>
                    <asp:TreeNode NavigateUrl="~/Admin/Masters/Customer.aspx" 
                        Text="Customer Details" Value="Customer Details"></asp:TreeNode>
                    <asp:TreeNode NavigateUrl="~/Admin/Masters/Vendor.aspx" Text="Vendor Details" 
                        Value="Vendor Details"></asp:TreeNode>
                </Nodes>
                <NodeStyle Width="100%" />
            </asp:TreeView>
        </td>
    </tr>
</table>
