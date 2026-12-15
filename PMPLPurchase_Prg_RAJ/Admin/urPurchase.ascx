<%@ Control Language="C#" AutoEventWireup="true" CodeFile="urPurchase.ascx.cs" Inherits="Admin_urPurchase" %>
<link href="../css/style.css" rel="stylesheet" type="text/css" />
<script src="../js/script.js" type="text/javascript"></script>
<div id="ddtopmenubar" class="urEmployee">
<ul>
<li><a href="Home.aspx">Home</a></li>
<li><a href="" rel="ddsubmenu1">Ticketing </a></li>
<li><a href="" rel="ddsubmenu2">Knowledege Base  </a></li>
<li><a href="" rel="ddsubmenu3">Asset Management </a></li>
<li><a href="" rel="ddsubmenu4">Utility </a></li>
</ul>
</div>

<script type="text/javascript">
ddlevelsmenu.setup("ddtopmenubar", "topbar")
</script>

<ul id="ddsubmenu1" class="ddsubmenustyle">
<li><a href="ServiceReq.aspx">New Request</a></li>
<li><a href="ViewSvcReq.aspx?req=my">My Requests</a></li>
</ul>

<!--Top Drop Down Menu 2 HTML-->
<ul id="ddsubmenu2" class="ddsubmenustyle">
<li><a href="ViewSolution.aspx">View Solution</a></li>
</ul>

<!--Top Drop Down Menu 3 HTML-->
<ul id="ddsubmenu3" class="ddsubmenustyle">
<li><a href="ViewPo.aspx">Purchase Order</a></li>
<li><a href="UserConfig.aspx">System Configuration</a></li>
<li><a href="RequsetHistory.aspx">Request History</a></li>
<li><a href= "Reports/StockInventoryReport.aspx" target="_blank">Stock Inventory Reports</a></li>
</ul>

<!--Top Drop Down Menu 4 HTML-->
<ul id="ddsubmenu4" class="ddsubmenustyle">
<li><a href="ChangePswd.aspx">Change Password</a></li></ul>
