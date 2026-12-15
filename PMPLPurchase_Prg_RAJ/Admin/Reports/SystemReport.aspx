<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SystemReport.aspx.cs" Inherits="Admin_Reports_SystemReport" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Systm Report</title>
    <link media="screen" href= "../../Css/dhtmlcalendar.css" rel="stylesheet" />
    <link href= "../../Css/Utility.css" rel="stylesheet" type="text/css" />
    <script src= "../../js/dhtmlcalendar.js" type="text/javascript"></script>
    <script src= "../../js/JS_Utility.js" type="text/javascript">        
        function btn_Close_onclick() {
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
 <div class="tblBorder">&nbsp;System&nbsp; Report</div>
    <form id="form1" runat="server">
   <div>    
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" >
    <ContentTemplate>
    <table align="center" cellpadding="0" cellspacing="0" width="100%">
        <%--<tr>
            <td bgcolor="#336699" class="tblBorder">&nbsp;System&nbsp; Report</td>
        </tr>--%>
        <tr>
            <td>
                <div id="Div_button">
                 <a id="displayText" href="javascript:toggle();">Hide</a>
               <%-- <p class="heading">Toggle Button </p>--%>
                <div id="toggleText" style="display: block">
                <table align="center" cellpadding="0" cellspacing="0" class="form">
                 <tr>
                        <td align="right">
                            &nbsp;</td>
                        <td align="right">
                            &nbsp;</td>
                        <td colspan="4">
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td align="center">
                            &nbsp;</td>
                        <td align="left">
                            Report Type</td>
                        <td>
                            <asp:DropDownList ID="ddl_ReportType" runat="server" Width="130px">
                            <asp:ListItem Value="0">Assigned System</asp:ListItem>
                            <asp:ListItem Value="1">UnAssigned System</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td colspan="2">System Type:</td>
                        <td><asp:DropDownList ID="ddl_SysType" runat="server" Width="130px">
                            </asp:DropDownList></td>
                    </tr>
                    <tr>
                        <td align="right"></td>
                        <td align="left">
                            Location:</td>
                        <td colspan="2">
                            <asp:DropDownList ID="ddl_Location" runat="server" Width="130px">
                            </asp:DropDownList>
                        </td>
                        <td>Department</td>
                        <td><asp:DropDownList ID="ddl_Dept" runat="server" Width="130px">
                            </asp:DropDownList></td>
                    </tr>
                    <tr>
                        <td></td>
                        <td></td>
                        <td colspan="4">
                            <asp:Label ID="lbl_Status" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="center" colspan="6">
                            <asp:Button ID="btn_Submit" runat="server" CssClass="ButtonRefresh" 
                                onclick="btn_Submit_Click" Text="GO" Width="75px" />
                            &nbsp;&nbsp;&nbsp;&nbsp;<input ID="btn_Close" class="ButtonRefresh" onclick="window.self.close();" 
                               type="button" value="Close" onclick="return btn_Close_onclick()" />&nbsp;</td>
                    </tr>
                    <tr>
                        <td align="right"></td>
                        <td align="right"></td>
                        <td align="left" colspan="4"></td>
                    </tr>
                </table>
                </div>
                </td>
        </tr>
        <tr>
            <td>
                <asp:Panel ID="pnl_Print" runat="server">
                    <table ID="Table3" align="center" border="0" cellPadding="0" cellSpacing="0" width="98%">
                        <tr>
                            <td align="center">
                                <asp:ImageButton ID="Imgbtn_excel" runat="server" BorderWidth="1px" 
                                    Height="24px" ImageUrl= "~/images/Excel.bmp" onclick="Imgbtn_excel_Click" 
                                    ToolTip="Export To Excel " Width="24px" /><img ID="img_print" alt="" border="1" height="24" onclick="PrintRptPID();" 
                                    src= "../../images/print.jpg" style="WIDTH: 24px; HEIGHT: 24px" width="24"></img></td>
                        </tr>
                    </table>
                </asp:Panel>
            </td>
        </tr>
        <tr>
            <td></td>
        </tr>
        <tr>
            <td><asp:GridView ID="gdv_Report" runat="server" AutoGenerateColumns="False" 
                    HeaderStyle-BorderColor="Gray" onrowdatabound="gdv_Report_RowDataBound" 
                    ShowFooter="True">
                    <Columns>
                        <asp:BoundField DataField="Srno" HeaderText="Srno" />
                        <asp:BoundField DataField="SystemID" HeaderText="System ID" />
                        <asp:BoundField DataField="Identification" HeaderText="Identification" />
                        <asp:BoundField DataField="ItemName" HeaderText="Description" />
                        <asp:BoundField DataField="SerialNum" HeaderText="Serial No" />
                        <asp:BoundField DataField="ProductNo" HeaderText="product No" />
                        <asp:BoundField DataField="ModelNo" HeaderText="Model No" />
                        <asp:BoundField DataField="TypeDesc" HeaderText="System Type" />
                        <asp:BoundField DataField="FullName" HeaderText="Assigned To" />
                        <asp:BoundField DataField="DeptName" HeaderText="Department" />
                        <asp:BoundField DataField="LocName" HeaderText="Location" />
                        <asp:BoundField DataField="StoreName" HeaderText="Store" />
                        <asp:BoundField DataField="SystemConfig" HeaderText="ConfigDetail"/>
                      </Columns>
                    <HeaderStyle BorderColor="Gray" />
                </asp:GridView>
            </td>
        </tr>
        <tr>
            <td>
            </td>
        </tr>
        <tr>
            <td align="center"></td>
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
