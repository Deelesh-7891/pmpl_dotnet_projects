<%@ Page Language="C#" AutoEventWireup="true" CodeFile="InvItemStatusReport.aspx.cs" Inherits="Admin_Reports_InvItemStatusReport" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Inventory Item Status Report</title>
       <link media="screen" href= "../../Css/dhtmlcalendar.css" rel="stylesheet" />
    <link href= "../../Css/Utility.css" rel="stylesheet" type="text/css" />
    <script src= "../../js/dhtmlcalendar.js" type="text/javascript"></script>
    <script src= "../../js/JS_Utility.js" type="text/javascript">        function btn_Close_onclick() {
        }
</script> 
<script type="text/javascript">
    function toggle() {
        var ele = document.getElementById("toggleText");
        var text = document.getElementById("displayText");
        if (ele.style.display == "block") {
            ele.style.display = "none";
            text.innerHTML = "Show";
        }
        else {
            ele.style.display = "block";
            text.innerHTML = "Hide";
        }
    } 
</script>  
</head>
<body>
 <div class="tblBorder">Inventory&nbsp;Item Status Report</div>
    <form id="form1" runat="server">
    <div>    
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" >
        <ContentTemplate>
    <table align="center" cellpadding="0" cellspacing="0" width="100%">
        <%--<tr>
            <td bgcolor="#336699" class="tblBorder">Inventory&nbsp;Item Status Report</td>
        </tr>--%>
        <tr>
            <td>
                <div id="Div_button">
                <a id="displayText" href="javascript:toggle();">Hide</a>
               <%-- <p class="heading">Toggle Button </p>--%>
                <div id="toggleText" style="display: block">
                <table align="center" cellpadding="0" cellspacing="0" 
                    class="" width="100%">
                 <tr>
                        <td align="right">
                            &nbsp;</td>
                        <td colspan="4">
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td align="left" class="style5">
                            Items Name:</td>
                        <td class="style5">
                            <asp:DropDownList ID="ddl_AllItems" runat="server" Width="130px">
                            </asp:DropDownList>
                        </td>
                        <td class="style5" colspan="2">
                            Location:</td>
                        <td class="style5"><asp:DropDownList ID="ddl_Location" runat="server" AutoPostBack="True" 
                                onselectedindexchanged="ddl_Location_SelectedIndexChanged" Width="130px">
                            </asp:DropDownList></td>
                    </tr>
                    <tr>
                        <td align="left" class="style5">
                            Store:</td>
                        <td class="style5" colspan="2">
                            <asp:DropDownList ID="ddl_Store" runat="server" Width="130px">
                            </asp:DropDownList>
                        </td>
                        <td class="style5">
                            Status:</td>
                        <td class="style5"><asp:DropDownList ID="ddl_Status" runat="server" Width="130px">
                                <asp:ListItem Value="0">----Select----</asp:ListItem>
                                <asp:ListItem>LIVE</asp:ListItem>
                                <asp:ListItem>REM</asp:ListItem>
                                <asp:ListItem>SCRAP</asp:ListItem>
                                <asp:ListItem Value="SCRAPREM">SCRAP REMOVE</asp:ListItem>
                            </asp:DropDownList></td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;</td>
                        <td colspan="4">
                            <asp:Label ID="lbl_Status" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="center" colspan="5">
                            <asp:Button ID="btn_Submit" runat="server" CssClass="ButtonRefresh" 
                                onclick="btn_Submit_Click" Text="GO" Width="75px" />
                            &nbsp;&nbsp;<input ID="btn_Close" class="ButtonRefresh" onclick="window.self.close();" 
                              type="button" value="Close" onclick="return btn_Close_onclick()" />&nbsp;</td>
                    </tr>
                    <tr>
                        <td align="right">
                            &nbsp;</td>
                        <td align="left" colspan="4">
                            &nbsp;</td>
                    </tr>
                </table>
                </div>
                </td>
        </tr>
        <tr>
            <td>
                <asp:Panel ID="pnl_Print" runat="server">
                    <table ID="Table3" align="center" border="0" cellPadding="0" cellSpacing="0" 
                        width="98%">
                        <tr>
                            <td align="center">
                                <asp:ImageButton ID="Imgbtn_excel" runat="server" BorderWidth="1px" 
                                    Height="24px" ImageUrl= "~/images/Excel.bmp" onclick="Imgbtn_excel_Click" 
                                    ToolTip="Export To Excel " Width="24px" />
                                &nbsp;<img ID="img_print" alt="" border="1" height="24" onclick="PrintRptPID();" 
                                    src= "../../images/print.jpg" style="WIDTH: 24px; HEIGHT: 24px" width="24"></img></td>
                        </tr>
                    </table>
                </asp:Panel>
            </td>
        </tr>
        <tr>
            <td>
            </td>
        </tr>
        <tr>
            <td align="center">
                <asp:GridView ID="gdv_Inventry" runat="server" AutoGenerateColumns="False" 
                    Width="100%">
                    <Columns>
                        <asp:BoundField DataField="SrNo" HeaderText="SrNo" />
                        <asp:BoundField DataField="systemid" HeaderText="System ID" />
                        <asp:BoundField DataField="ItemCode" HeaderText="Item Code" />
                        <asp:BoundField DataField="ItemName" HeaderText="Item Name" />
                        <asp:BoundField DataField="ProductNo" HeaderText="Product No" />
                        <asp:BoundField DataField="ModelNo" HeaderText="Model No" />
                        <asp:BoundField DataField="ItemStatus" HeaderText="Item Status" />
                        <asp:BoundField DataField="LocName" HeaderText="Location" />
                        <asp:BoundField DataField="StoreName" HeaderText="Store" />
                    </Columns>
                </asp:GridView>
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
        </tr>
    </table>
    </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="Imgbtn_excel" />
        </Triggers>
    </asp:UpdatePanel>
    
    </div>
    </form>
</body>
</html>
