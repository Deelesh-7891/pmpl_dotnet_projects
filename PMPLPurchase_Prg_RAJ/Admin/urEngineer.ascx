<%@ Control Language="C#" AutoEventWireup="true" CodeFile="urEngineer.ascx.cs" Inherits="Admin_urEngineer" %>

<link href="../Css/style.css" rel="stylesheet" type="text/css" />
<script src="../js/script.js" type="text/javascript"></script>
<div id="ddtopmenubar" class="urEngineer">
<ul>
<li><a href="Home.aspx">Home</a></li>
<li><a href="#" rel="ddsubmenu1">Ticketing </a></li>
<li><a href="#" rel="ddsubmenu2">Knowledege Base  </a></li>
<li><a href="#" rel="ddsubmenu3">Asset Management </a></li>
<li><a href="#" rel="ddsubmenu4">Utility </a></li>
<li><a href="#" rel="ddsubmenu5">Admin  </a></li>
</ul>
</div>

<script type="text/javascript">
ddlevelsmenu.setup("ddtopmenubar", "topbar")
</script>

<ul id="ddsubmenu1" class="ddsubmenustyle">
<li><a href="ServiceReq.aspx">New Request</a></li>
<li><a href="ViewSvcReq.aspx?req=my">My Requests</a></li>
<li><a href="ViewSvcReq.aspx?req=ass">Assigned Requests</a></li>
<li><a href="ViewSvcReq.aspx?req=all">All Requests</a></li>
<li><a href="ViewSchedule.aspx">My Tasks</a></li></ul>

<!--Top Drop Down Menu 2 HTML-->
<ul id="ddsubmenu2" class="ddsubmenustyle">
<li><a href="Solution.aspx">New Solution</a></li>
<li><a href="ViewSolution.aspx">View Solution</a></li></ul>


<!--Top Drop Down Menu 3 HTML-->

<ul id="ddsubmenu3" class="ddsubmenustyle">
<li><a href="UserConfig.aspx">System Configuration</a></li>
<li><a href="RequsetHistory.aspx">Request History</a></li>
</ul>

<!--Top Drop Down Menu 4 HTML-->
<ul id="ddsubmenu4" class="ddsubmenustyle">
<li><a href="ChangePswd.aspx">Change Password</a></li>
</ul>

<!--Top Drop Down Menu 5 HTML-->
<ul id="ddsubmenu5" class="ddsubmenustyle">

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
					<li><a href="SLAList.aspx">SLA Details</a></li>
					</ul>
</li>

	<li><a href="#">Organizational Details</a>
 				    <ul>
					<li><a href="Masters/LocationMaster.aspx">Location</a></li>
					<li><a href="Masters/PlantMaster.aspx">Plant</a></li>
					<li><a href="Masters/DepartmentMaster.aspx">Department</a></li>
					<li><a href="HolidaysDetails.aspx">Holidays</a></li>
					<li><a href="WorkingHours.aspx">Working Hours</a></li>
					<li><a href="Masters/MailServerDetail.aspx">Mail Server</a></li>
					</ul>
</li>

	<li><a href="#">User Details</a>
  					<ul>
					<li><a href="Masters/DesignationMaster.aspx">Designation</a></li>
					<li><a href="Masters/RoleMaster.aspx">Role</a></li>
					<li><a href="Masters/UserMaster.aspx">User</a></li>
					</ul></li>
					
			<li><a href="Masters/Customer.aspx">Customer Details</a></li>
			<li><a href="Masters/Vendor.aspx">Vendor Details</a></li>
</ul>