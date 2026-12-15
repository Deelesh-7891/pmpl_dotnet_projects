<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AMC_Report.aspx.cs" Inherits="Admin_Reports_AMC_Report"  Title="AMC Details"%>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>AMC History</title>
    <script src="http://ajax.microsoft.com/ajax/jquery/jquery-1.4.2.min.js" type="text/javascript"></script>
    <link href="../../styles/jquery.datepick.css" rel="stylesheet" type="text/css" />
    <link href="../../styles/style.css" rel="stylesheet" type="text/css" />
    <script src="../../js/jquery.datepick.js" type="text/javascript"></script>
    
    
    
    <script src="../../js/datetimepicker.js" type="text/javascript"></script>
    <link media="screen" href= "../../Css/dhtmlcalendar.css" rel="stylesheet" />
    <link href= "../../Css/Utility.css" rel="stylesheet" type="text/css" />
    <script src= "../../js/dhtmlcalendar.js" type="text/javascript"></script>
    <script src= "../../js/JS_Utility.js" type="text/javascript">function btn_Close_onclick() {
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
 <div class="tblBorder">AMC Details&nbsp; Report</div>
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
            <td bgcolor="#336699" class="tblBorder">&nbsp;AMC Details&nbsp; Report</td>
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
                        <td colspan="3">
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td class="style5">
                            AMC From:</td>
                        <td class="style5">
                            <asp:TextBox ID="txt_FromDate" runat="server"></asp:TextBox>
                            
                          <img ID="img_FromDate" visible="false"  runat="server" alt="" src="~/images/Calendar1.jpg" border="0"/>
                            <%--<img ID="img_FromDate" runat="server" alt="" src="~/images/Calendar1.jpg" />--%>&nbsp;&nbsp; &nbsp;
                            </td>
                        <td class="style5">
                            To Date:</td>
                        <td class="style5">
                        <asp:TextBox ID="txt_ToDate" runat="server" MaxLength="50"></asp:TextBox>
                        
                          <img ID="img_ToDate" runat="server" visible="false" alt="" src="~/images/Calendar1.jpg" border="0"/>
                            <%--<img ID="img_ToDate" runat="server" alt="" src="~/images/Calendar1.jpg" /></td>--%>
                    </tr>
                    <tr>
                        <td align="left" class="style5">
                            AMC Code:</td>
                        <td colspan="3" class="style5">
                            <asp:DropDownList ID="ddl_AMCCode" runat="server">
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;</td>
                        <td colspan="3">
                            <asp:Label ID="lbl_Status" runat="server"></asp:Label>
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td align="center" colspan="4">
                            <asp:Button ID="btn_Submit" runat="server" CssClass="ButtonRefresh" 
                                onclick="btn_Submit_Click" Text="GO" Width="75px" />
                            &nbsp;&nbsp;&nbsp;&nbsp;<input ID="btn_Close" class="ButtonRefresh" onclick="window.self.close();" 
                              type="button" value="Close" onclick="return btn_Close_onclick()" /> </td>
                    </tr>
                    <tr>
                        <td align="right">
                            &nbsp;</td>
                        <td align="left" colspan="3">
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
                <asp:GridView ID="gdv_Report" runat="server" AutoGenerateColumns="False" 
                    HeaderStyle-BorderColor="Gray" 
                    Width="100%" onrowcreated="gdv_Report_RowCreated">
                    <Columns>
                        <asp:BoundField DataField="SrNo" HeaderText="SrNo" />
                        <asp:BoundField DataField="AMCID" HeaderText="AMCID" />
                        <asp:BoundField DataField="AMC_CODE" HeaderText="AMC Code" />
                        <asp:BoundField DataField="AMC_From" HeaderText="AMC From" />
                        <asp:BoundField DataField="AMC_To" HeaderText="AMC TO" />
                        <asp:BoundField DataField="systemid" HeaderText="System ID" />
                        <asp:BoundField DataField="SerialNum" HeaderText="Serial No" />
                        <asp:BoundField DataField="ProductNo" HeaderText="Product No" />
                        <asp:BoundField DataField="amc_amount" HeaderText="Amount" />
                        <asp:BoundField DataField="VendName" HeaderText="Vendor Name" />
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
