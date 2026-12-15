<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SoftwareReport.aspx.cs" Inherits="Admin_Reports_SoftwareReport" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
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
<div class="tblBorder">Software Report</div>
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
                            Status:&nbsp;
                        </td>
                        <td align="left" class="style5"><asp:DropDownList ID="ddl_SoftwareStatus" 
                                runat="server" Width="150px">
                            <asp:ListItem>All Records</asp:ListItem>
                            <asp:ListItem>Active Records</asp:ListItem>
                            <asp:ListItem>InActive Records</asp:ListItem>
                            </asp:DropDownList> </td>
                        <td class="style5" align="left">
                            Software Name:</td>
                        <td class="style5">
                            <asp:DropDownList ID="ddl_Software" runat="server" Width="150px">
                            </asp:DropDownList></td>
                    </tr>
                    <tr>
                        <td align="left" class="style5">
                            Category:</td>
                        <td align="left" class="style5" colspan="2">
                        <asp:DropDownList ID="ddl_Category" runat="server" Width="150px">
                            <asp:ListItem Selected="True" Value="0">---- Select ----</asp:ListItem>
                            <asp:ListItem>Freeware</asp:ListItem>
                            <asp:ListItem>Licensed</asp:ListItem>
                            </asp:DropDownList></td>
                        <td class="style5">
                            
                            Vendor:</td>
                        <td class="style5"><asp:DropDownList ID="ddl_Vendor" runat="server" Width="150px">
                            </asp:DropDownList></td>
                    </tr>
                    <tr>
                        <td align="left" class="style5">
                            Purchase From :</td>
                        <td align="left" class="style5" colspan="2">
                        <asp:TextBox ID="txt_FromDate"  runat="server"></asp:TextBox>
                        
                          <img ID="img_FromDate" runat="server" visible="false" alt="" src="~/images/Calendar1.jpg" border="0"/>
                        <td class="style5">
                            
                            Purchase To :</td>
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
                                    Height="24px" ImageUrl= "~/images/Excel.bmp" 
                                    ToolTip="Export To Excel " Width="24px" onclick="Imgbtn_excel_Click" />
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
                    HeaderStyle-BorderColor="Gray" ShowFooter="True" 
                    Width="100%" onrowcreated="gdv_Report_RowCreated" 
                    onrowdatabound="gdv_Report_RowDataBound">
                    <Columns>
                        <asp:BoundField HeaderText="Sr. No" />
                        <asp:BoundField DataField="prodid" HeaderText="prodid" />
                        <asp:BoundField DataField="prodname" HeaderText="Software" />
                        <asp:BoundField DataField="version" HeaderText="Version" />
                        <asp:BoundField DataField="swtype" HeaderText="Type" />
                        <asp:BoundField DataField="PurchDate" HeaderText="Purchase Date" />
                        <asp:BoundField DataField="vendname" HeaderText="Vendor" />
                        <asp:BoundField DataField="Status" HeaderText="Status" />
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
