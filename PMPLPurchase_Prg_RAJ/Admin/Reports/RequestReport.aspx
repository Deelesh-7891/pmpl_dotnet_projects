<%@ Page Language="C#" AutoEventWireup="true" CodeFile="RequestReport.aspx.cs" Inherits="Admin_Reports_RequestReport" Title="Service Request Report" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Request Report</title>
    <script src="../../js/JS_Utility.js" type="text/javascript"></script>
    <script src="../../js/datetimepicker.js" type="text/javascript"></script>
    <link media="screen" href= "../../Css/dhtmlcalendar.css" rel="stylesheet" />
    <link href= "../../Css/Utility.css" rel="stylesheet" type="text/css" />
    <script src= "../../js/dhtmlcalendar.js" type="text/javascript"></script>
    
    <script src="http://ajax.microsoft.com/ajax/jquery/jquery-1.4.2.min.js" type="text/javascript"></script>
    <link href="../../styles/jquery.datepick.css" rel="stylesheet" type="text/css" />
    <link href="../../styles/style.css" rel="stylesheet" type="text/css" />
    <script src="../../js/jquery.datepick.js" type="text/javascript"></script>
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
    </head>
<body>

   <div class="tblBorder">Service Request Report</div>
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
            <td class="tblBorder">&nbsp;&nbsp;Service Request Report</td>
        </tr>--%>
        <tr>
            <td>
                <div id="Div_button">
                <a id="displayText" href="javascript:toggle();">Hide</a>
               <%-- <p class="heading">Toggle Button </p>--%>
                <div id="toggleText" style="display: block">
                <table align="center" cellpadding="0" cellspacing="0" class="form">
                 <tr>
                        <td align="left" class="style2" colspan="3">
                            </td>
                        <td colspan="2">
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td align="left" class="style5" colspan="2" >
                            Category:&nbsp;
                        </td>
                        <td align="left" class="style5"><asp:DropDownList ID="ddl_Category" runat="server" Width="150px">
                            </asp:DropDownList> </td>
                        <td class="style5" align="left">
                            Status:</td>
                        <td class="style5">
                            <asp:DropDownList ID="ddl_Status" runat="server" Width="150px">
                            </asp:DropDownList></td>
                    </tr>
                    <tr>
                        <td align="left" class="style5">
                            Priority:</td>
                        <td align="left" class="style5" colspan="2">
                        <asp:DropDownList ID="ddl_Priority" runat="server" Width="150px">
                            </asp:DropDownList></td>
                        <td class="style5">
                            
                            By Service Engg:</td>
                        <td class="style5"><asp:DropDownList ID="ddl_SvcEngg" runat="server" Width="150px">
                            </asp:DropDownList></td>
                    </tr>
                    <tr>
                        <td align="left" class="style5">
                            By Requester:</td>
                        <td align="left" class="style5" colspan="2"><asp:DropDownList ID="ddl_Requester" runat="server" Width="150px">
                            </asp:DropDownList></td>
                        <td class="style5">
                            
                            Location:</td>
                        <td class="style5">
                        <asp:DropDownList ID="ddl_location" runat="server" AutoPostBack="True" 
                                onselectedindexchanged="ddl_location_SelectedIndexChanged" Width="150px">
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" class="style5">
                            Interval:</td>
                        <td align="left" class="style5" colspan="2"><asp:DropDownList ID="ddl_Interval" runat="server" Width="150px" 
                                AutoPostBack="True" onselectedindexchanged="ddl_Interval_SelectedIndexChanged">
                                <asp:ListItem Value="0">--- Select ----</asp:ListItem>
                                <asp:ListItem Value="1">Quarter 1</asp:ListItem>
                                <asp:ListItem Value="2">Quarter 2</asp:ListItem>
                                <asp:ListItem Value="3">Quarter 3</asp:ListItem>
                                <asp:ListItem Value="4">Quarter 4</asp:ListItem>
                                <asp:ListItem Value="5">Yearly</asp:ListItem>
                            </asp:DropDownList></td>
                        <td class="style5">
                            
                            Store:</td>
                        <td class="style5">
                        <asp:DropDownList ID="ddl_Store" runat="server" Width="150px">
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" class="style5">
                            From Date:</td>
                        <td align="left" class="style5" colspan="2">
                        <asp:TextBox ID="txt_FromDate"  runat="server"></asp:TextBox>
                        
                          <img ID="img_FromDate" runat="server" visible="false" alt="" src="~/images/Calendar1.jpg" border="0"/>
                        <td class="style5">
                            
                            To Date</td>
                        <td class="style5">
                        <asp:TextBox ID="txt_ToDate"  runat="server"></asp:TextBox>
                            &nbsp;
                            <%--<img ID="img_ToDate" runat="server" alt="" src="~/images/Calendar1.jpg" />--%>
                             <%--<input type="text" id="demo1" maxlength="25" size="25" />--%>
                            
                            <img ID="img_ToDate" runat="server" visible="false" alt="" src="~/images/Calendar1.jpg" border="0"/>
                        </td>
                    </tr>
                    <tr align="center">
                        <td colspan="5" align="center" class="style5">
                            <asp:Label ID="lbl_Status" runat="server"></asp:Label>
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td align="center" height="45" class="style2" colspan="5" valign="middle">
                            <asp:Button ID="btn_Submit" runat="server" CssClass="ButtonRefresh" 
                                onclick="btn_Submit_Click" Text="GO" Width="75px" />
                            <input ID="btn_Close" class="ButtonRefresh" onclick="window.self.close();" 
                               type="button" value="Close" onclick="return btn_Close_onclick()" /></td>
                    </tr>
                </table></div>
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
            <td >
                <asp:GridView ID="gdv_Report" runat="server" AutoGenerateColumns="False" 
                    HeaderStyle-BorderColor="Gray" onsorting="gdv_Report_Sorting" ShowFooter="True" 
                    Width="100%" onrowdatabound="gdv_Report_RowDataBound">
                    <Columns>
                        <asp:BoundField HeaderText="Sr. No" />
                        <asp:BoundField DataField="SRID" HeaderText="Ticket No" SortExpression="SRID" />
                        <asp:BoundField DataField="RequesterName" HeaderText="Requester Name" 
                            SortExpression="RequesterName" />
                        <asp:BoundField DataField="DesigName" HeaderText="Designation" 
                            SortExpression="DesigName" />
                        <asp:BoundField DataField="DeptName" HeaderText="Department" />
                        <asp:BoundField DataField="SystemID" HeaderText="System ID" />
                        <asp:BoundField DataField="SystemType" HeaderText="System Type" />
                        <asp:BoundField DataField="LocName" HeaderText="Location" />
                        <asp:BoundField DataField="StoreName" HeaderText="Store" />
                        <asp:BoundField DataField="AssignedToName" HeaderText="Service Engineer" 
                            SortExpression="AssignedToName" />
                        <asp:BoundField DataField="CatName" HeaderText="Category" />
                        <asp:BoundField DataField="SubCatName" HeaderText="Sub Category" />
                        <asp:BoundField DataField="ReqStatusName" HeaderText="Status" />
                        <asp:BoundField DataField="PrName" HeaderText="Priority" />
                        <asp:BoundField DataField="CreatedOn" HeaderText="CreatedOn" DataFormatString="{0:dd/MM/yyyy}" />
                    </Columns>
                    <%--<HeaderStyle BackColor= "#CCCCFF" />
                                <FooterStyle BackColor="#CCCCFF"/>--%><HeaderStyle 
                        BorderColor="Gray" />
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