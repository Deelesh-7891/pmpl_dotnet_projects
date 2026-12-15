<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TaskScheduleReport.aspx.cs" EnableEventValidation="false" Inherits="Admin_Reports_TaskScheduleReport" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
<title> Task Schedule </title>

 <script src="http://ajax.microsoft.com/ajax/jquery/jquery-1.4.2.min.js" type="text/javascript"></script>
    <link href="../../styles/jquery.datepick.css" rel="stylesheet" type="text/css" />
    <link href="../../styles/style.css" rel="stylesheet" type="text/css" />
    <script src="../../js/jquery.datepick.js" type="text/javascript"></script>

    <script src="../../js/datetimepicker.js" type="text/javascript"></script>
    <link media="screen" href= "../../Css/dhtmlcalendar.css" rel="stylesheet" />
    <link href= "../../Css/Utility.css" rel="stylesheet" type="text/css" />
    <script src= "../../js/dhtmlcalendar.js" type="text/javascript"></script>
    <script src= "../../js/JS_Utility.js" type="text/javascript">        function btn_Close_onclick() {
        }</script>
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

<script type="text/javascript">


    $(function() {
        $('#<%= txt_FromDate.ClientID %>').datepick({ dateFormat: 'dd/mm/yyyy' });
        $('#<%= txt_ToDate.ClientID %>').datepick({ dateFormat: 'dd/mm/yyyy' });
    });


    function load() {
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequest);
    }

    function EndRequest() {
        $(function() {
            $('#<%= txt_FromDate.ClientID %>').datepick({ dateFormat: 'dd/mm/yyyy' });
            $('#<%= txt_ToDate.ClientID %>').datepick({ dateFormat: 'dd/mm/yyyy' });
        });
    }
                
    </script>
    <style type="text/css">
* {
 margin: 0;
 padding: 0;
}

*
{
	padding:0px;
	margin:0px;
}
a
{
	font-family:Arial, Helvetica, sans-serif;
	font-size:12px;
	font-weight:normal;
	color:Black;
	text-decoration:none;
}
    </style>
</head>
<body>
<div class="tblBorder">TaskSchedule&nbsp; Report</div>
    <form id="form1" runat="server">
    <div>    
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" >
        <ContentTemplate>
        <script type="text/javascript" language="javascript">
            Sys.Application.add_load(load);

            </script>
        
        
    <table align="center" cellpadding="0" cellspacing="0" width="100%">
        <%--<tr>
            <td bgcolor="#336699" class="tblBorder">TaskSchedule&nbsp; Report</td>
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
                            Task Status:</td>
                        <td class="style5">
                            <asp:DropDownList ID="ddl_TaskStatus" runat="server" Width="150px">
                                <asp:ListItem Selected="True" Value="0">----Select----</asp:ListItem>
                                <asp:ListItem>Open</asp:ListItem>
                                <asp:ListItem>Close</asp:ListItem>
                                <asp:ListItem>Onhold</asp:ListItem>
                                <asp:ListItem>Resolved</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td class="style5" colspan="2">
                            Technician:</td>
                        <td class="style5"><asp:DropDownList ID="ddl_Technician" runat="server" AutoPostBack="True" 
                                Width="150px">
                            </asp:DropDownList></td>
                    </tr>
                    <tr>
                        <td align="left" class="style5">
                            From Date:</td>
                        <td class="style5" colspan="2" align="left">
                        <asp:TextBox ID="txt_FromDate"  runat="server"></asp:TextBox>
                        
                          <img ID="img_FromDate" runat="server" visible="false" alt="" src="~/images/Calendar1.jpg" border="0"/>
                            <%--<img ID="img_FromDate" runat="server" alt="" src="~/images/Calendar1.jpg" /></td>--%>
                        <td class="style5">
                            To Date: </td>
                        <td class="style5">
                        <asp:TextBox ID="txt_ToDate"  runat="server" MaxLength="50"></asp:TextBox>
                        
                          <img ID="img_ToDate" runat="server" visible="false" alt="" src="~/images/Calendar1.jpg" border="0"/>
                            <%--<img ID="img_ToDate" runat="server" alt="" src="~/images/Calendar1.jpg" /></td>--%>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;</td>
                        <td class="style5" colspan="4">
                            <asp:Label ID="lbl_Msg" runat="server"></asp:Label>
                            &nbsp;&nbsp; &nbsp;&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td align="center" colspan="5">
                            <asp:Button ID="btn_Submit" runat="server" CssClass="ButtonRefresh" 
                                onclick="btn_Submit_Click" Text="GO" Width="75px" />
                            &nbsp;&nbsp;&nbsp;&nbsp;<input ID="btn_Close" class="ButtonRefresh" onclick="window.self.close();" 
                                     type="button" value="Close" onclick="return btn_Close_onclick()" /> </td>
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
                &nbsp;</td>
        </tr>
        <tr>
            <td>
                <asp:GridView ID="gv_Schedule" runat="server" AllowPaging="True" 
                    AllowSorting="True" AutoGenerateColumns="False" DataKeyNames="TaskID" 
                    SkinID="NewGrid" Width="100%" BorderColor="#660033" BorderStyle="Solid" 
                    BorderWidth="1px" ShowFooter="True" onrowcreated="gv_Schedule_RowCreated">
                    <Columns>
                        <asp:BoundField DataField="SrNo" HeaderText="SrNo" />
                        <asp:BoundField DataField="TaskTitle" HeaderText="Task Title" />
                        <asp:BoundField DataField="TaskDesc" HeaderText="TaskDesc" />
                        <asp:BoundField DataField="SchStrtDate" HeaderText="Schedule Start" />
                        <asp:BoundField DataField="ScheduleEnd" HeaderText="Schedule End" />
                        <asp:BoundField DataField="TechnicianID" HeaderText="TechnicianID" />
                        <asp:BoundField DataField="EmpName" HeaderText="Technitian" />
                        <asp:BoundField DataField="SchStatus" HeaderText="Status" />
                    </Columns>
                    <PagerStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                </asp:GridView>
            </td>
        </tr>
        <tr>
            <td>
            </td>
        </tr>
        <tr>
            <td align="center">
                &nbsp;</td>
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
