<%@ Control Language="C#" AutoEventWireup="true" CodeFile="urAdmin.ascx.cs" Inherits="Admin_urAdmin" %>

<link href="../Css/style.css" rel="stylesheet" type="text/css" />
<script src="../js/script.js" type="text/javascript"></script>
<div id="ddtopmenubar" class="mattblackmenu">
<ul>
<li><a href="Home.aspx">Home</a></li>
<li><a href="#" rel="ddsubmenu1">Ticketing </a></li>
<li><a href="#" rel="ddsubmenu2">Knowledege Base  </a></li>
<li><a href="#" rel="ddsubmenu3">Asset Management </a></li>
<li><a href="#" rel="ddsubmenu4">Reports </a></li>
<li><a href="#" rel="ddsubmenu5">Utility </a></li>
<li><a href="#" rel="ddsubmenu6">Admin  </a></li>
</ul>
</div>

<script type="text/javascript">
    ddlevelsmenu.setup("ddtopmenubar", "topbar")
</script>

<ul id="ddsubmenu1" class="ddsubmenustyle">
<li><a href="ServiceReq.aspx">New Request</a></li>
<li><a href="ViewSvcReq.aspx?req=my">My Requests</a></li>			
<li><a href="ViewSvcReq.aspx?req=all">All Requests</a></li>
<li><a href="ScheduleTask.aspx?mode=N">My Tasks</a></li>
<li><a href="ViewSchedule.aspx">All Tasks</a></li>
<li><a href="ViewReqTemplate.aspx">Request Template</a></li>
<li><a href="ViewScheduleLeave.aspx">Leave Schedule</a></li>
</ul>

<!--Top Drop Down Menu 2 HTML-->
<ul id="ddsubmenu2" class="ddsubmenustyle">
<li><a href="Solution.aspx">New Solution</a></li>
<li><a href="ViewSolution.aspx">View Solution</a></li>
</ul>


<!--Top Drop Down Menu 3 HTML-->

<ul id="ddsubmenu3" class="ddsubmenustyle">
<li><a href="./ViewPo.aspx">Purchase Order</a></li>
<li><a href="./ViewGRPO.aspx">Goods Receipt PO</a></li>
<li><a href="./ViewItems.aspx">Inventory</a></li>
<li><a href="./InventoryTransfer.aspx">Inventory Transfer</a></li>
<li><a href="./ViewAMC.aspx">AMC</a></li>
<li><a href="./ViewSwDetails.aspx">Software Asset</a></li>
<li><a href="#">System</a>
  <ul>
<li><a href="./Masters/SystemType.aspx">System Type</a></li>
<li><a href= "./SystemList.aspx">Create System</a></li>
<li><a href="./SystemAllocation.aspx">System Allocation</a></li>
<li><a href="./UserConfig.aspx">System Configuration</a></li>
<li><a href="./RequsetHistory.aspx">Request History</a></li> </ul></li>
<li><a href="./Masters/ItemGroupMaster.aspx">Item Group</a></li>
<li><a href="./Masters/ItemMaster.aspx">Item Master</a></li>
<li><a href="./Masters/Store.aspx">Store Master</a></li>
</ul>

<!--Top Drop Down Menu 4 HTML-->

<ul id="ddsubmenu4" class="ddsubmenustyle">
<li><a href= "Reports/RequestReport.aspx" target="_blank">Request Reports</a></li>
<li><a href= "Reports/SoftwareReport.aspx" target="_blank">Software Reports</a></li>
<li><a href= "Reports/SystemReport.aspx" target="_blank">System Reports</a></li>
<li><a href= "Reports/InventoryReport.aspx" target="_blank">Inventory Reports</a></li>
<li><a href= "Reports/StockInventoryReport.aspx" target="_blank">Stock Inventory Reports</a></li>
<li><a href="Reports/InvItemStatusReport.aspx" target="_blank">Inventory Item status</a></li>
<li><a href="Reports/TaskScheduleReport.aspx" target="_blank">Task Schedule Report</a></li>
<li><a href="Reports/AMCHistory.aspx" target="_blank">AMC History</a></li>
<li><a href="Reports/AMC_Report.aspx" target="_blank">AMC Details</a></li>
<li><a href="Reports/UserReport.aspx" target="_blank">User Details</a></li>
<li><a href="DashBoardReport/GraphicalReports.aspx" target="_blank">Graph Reports</a></li>
</ul>
<!--Top Drop Down Menu 5 HTML-->
<ul id="ddsubmenu5" class="ddsubmenustyle">
<li><a href="ChangePswd.aspx">Change Password</a></li>
<li><a href="ImgUpload.aspx">Change Logo</a></li>
</ul>

<!--Top Drop Down Menu 6 HTML-->
<ul id="ddsubmenu6" class="ddsubmenustyle">

<li><a href="#">HelpDesk</a>
  <ul>
                    <li><a href="Masters/Category.aspx">Request Category</a></li>
					<li><a href="Masters/SubCategory.aspx">Request SubCategory</a></li>
					<li><a href= "Masters/AmcGroup.aspx">AMC Group</a></li>
					<li><a href="Masters/RequestItem.aspx">Request Item</a></li>
					<li><a href="Masters/RequestStatus.aspx">Request Status</a></li>
					<li><a href="Masters/LevelMaster.aspx">Level</a></li>

					<li><a href="Masters/ModeMaster.aspx">Mode</a></li>
					<li><a href="Masters/PriorityMaster.aspx">Priority</a></li>
					<li><a href="SLAList.aspx">SLA Details</a></li></ul>
</li>

<li><a href="#">Organizational Details</a>
  <ul>
					<li><a href="Masters/LocationMaster.aspx">Location</a></li>
					<li><a href="Masters/PlantMaster.aspx">Plant</a></li>
					<li><a href="Masters/DepartmentMaster.aspx">Department</a></li>
					<li><a href="HolidaysDetails.aspx">Holidays</a></li>
					<li><a href="WorkingHours.aspx">Working Hours</a></li>
					<li><a href="Masters/MailServerDetail.aspx">Mail Server</a></li></ul>
</li>

<li><a href="#">User Details</a>
  <ul>
					<li><a href="Masters/DesignationMaster.aspx">Designation</a></li>
					<li><a href="Masters/RoleMaster.aspx">Role</a></li>
					<li><a href="Masters/UserMaster.aspx">User</a></li></ul>
</li>
					<li><a href="Masters/Vendor.aspx">Customer Details</a></li>
					<li><a href="Masters/Vendor.aspx">Vendor Details</a></li>
</ul>
