<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SvcReqCrptreport.aspx.cs" Inherits="Admin_DashBoardReport_SvcReqCrptreport" EnableViewState="true" %>

<%@ Register assembly="CrystalDecisions.Web, Version=10.5.3700.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" namespace="CrystalDecisions.Web" tagprefix="CR" %>

<%@ Register assembly="System.Web.DataVisualization, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" namespace="System.Web.UI.DataVisualization.Charting" tagprefix="asp" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
     <link media="screen" href= "../../Css/dhtmlcalendar.css" rel="stylesheet" />
    <link href="../../Css/Utility.css" rel="stylesheet" type="text/css" />
   
    <script src="../../js/dhtmlcalendar.js" type="text/javascript"></script>
    <script src= "../../js/JS_Utility.js" type="text/javascript">        function btn_Close_onclick() {
        }
</script> 
    <style type="text/css">
        .style1
        {
            height: 19px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div>    
                            <asp:ScriptManager ID="ScriptManager1" runat="server">
                            </asp:ScriptManager>
                            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                <ContentTemplate>
                                    <table align="center" cellpadding="0" cellspacing="0" width="100%" 
    id="tblmain" runat="server" class="tbl">
                                        <tr>
                                            <td bgcolor="#336699" class="tblBorder">
                                                &nbsp;&nbsp;Service Request Report</td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <div id="Div_button">
                                                    <table align="center" cellpadding="0" cellspacing="0" width="100%">
                                                        <tr>
                                                            <td align="right" height="10px">
                                                            </td>
                                                            <td>
                                                            </td>
                                                            <td>
                                                            </td>
                                                            <td>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="msg" colspan="4">
                                                                <asp:Label ID="lbl_Status" runat="server"></asp:Label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="tbl-tdtext" width="15%">
                                                                Report:</td>
                                                            <td width="40%">
                                                                <asp:DropDownList ID="ddl_Report" 
                                runat="server" CssClass="ddl">
                                                                    <asp:ListItem>Ticketing Report</asp:ListItem>
                                                                    <asp:ListItem>Service Request(Location)</asp:ListItem>
                                                                    <asp:ListItem>Store Wise Report</asp:ListItem>
                                                                    <asp:ListItem>Issue Type</asp:ListItem>
                                                                    <asp:ListItem>PriorityWiseReport</asp:ListItem>
                                                                    <asp:ListItem>Requester Wise Report</asp:ListItem>
                                                                    <asp:ListItem>Service Engg. Wise Report</asp:ListItem>
                                                                    <asp:ListItem>Performance Summary Status</asp:ListItem>
                                                                </asp:DropDownList>
                                                            </td>
                                                            <td width="15%" class="tbl-tdtext">
                                                                Status:
                                                            </td>
                                                            <td align="left">
                                                                <asp:DropDownList ID="ddl_Status" runat="server" CssClass="ddl">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="tbl-tdtext">
                                                                Category:</td>
                                                            <td align="left">
                                                                <asp:DropDownList ID="ddl_Category" runat="server" CssClass="ddl">
                                                                </asp:DropDownList>
                                                            </td>
                                                            <td class="tbl-tdtext">
                                                                Priority:</td>
                                                            <td align="left">
                                                                <asp:DropDownList ID="ddl_Priority" runat="server" CssClass="ddl">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="tbl-tdtext">
                                                                By Service Engg.:</td>
                                                            <td align="left">
                                                                <asp:DropDownList ID="ddl_SvcEngg" runat="server" CssClass="ddl">
                                                                </asp:DropDownList>
                                                            </td>
                                                            <td class="tbl-tdtext">
                                                                By requester:</td>
                                                            <td align="left">
                                                                <asp:DropDownList ID="ddl_Requester" runat="server" CssClass="ddl">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="tbl-tdtext">
                                                                Location:</td>
                                                            <td align="left">
                                                                <asp:DropDownList ID="ddl_Location" runat="server" 
                                onselectedindexchanged="ddl_Location_SelectedIndexChanged" 
                                AutoPostBack="True" CssClass="ddl">
                                                                </asp:DropDownList>
                                                            </td>
                                                            <td class="tbl-tdtext">
                                                                Store:</td>
                                                            <td align="left">
                                                                <asp:DropDownList ID="ddl_Store" runat="server" CssClass="ddl">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="tbl-tdtext">
                                                                Interval:</td>
                                                            <td align="left">
                                                                <asp:DropDownList ID="ddl_Interval" runat="server" AutoPostBack="True" 
                                onselectedindexchanged="ddl_Interval_SelectedIndexChanged" CssClass="ddl">
                                                                    <asp:ListItem Value="0">--- Select ----</asp:ListItem>
                                                                    <asp:ListItem Value="1">Quarter 1</asp:ListItem>
                                                                    <asp:ListItem Value="2">Quarter 2</asp:ListItem>
                                                                    <asp:ListItem Value="3">Quarter 3</asp:ListItem>
                                                                    <asp:ListItem Value="4">Quarter 4</asp:ListItem>
                                                                    <asp:ListItem Value="5">Yearly</asp:ListItem>
                                                                </asp:DropDownList>
                                                            </td>
                                                            <td>
                                                                &nbsp;</td>
                                                            <td>
                                                                &nbsp;</td>
                                                        </tr>
                                                        <tr>
                                                            <td class="tbl-tdtext" height="10">
                                                                From Date:</td>
                                                            <td align="left" colspan="3">
                                                                <asp:TextBox ID="txt_FromDate" runat="server" CssClass="ddl"></asp:TextBox>
                                                                <img ID="img_FromDate" runat="server" alt="" src="~/images/Calendar1.jpg" /><span 
                                                                    class="tbl-tdtext">&nbsp; 
                            To</span><asp:TextBox 
                                ID="txt_ToDate" runat="server" CssClass="ddl"></asp:TextBox>
                                                                <img ID="img_ToDate" runat="server" alt="" src="~/images/Calendar1.jpg" /></td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                            </td>
                                                            <td>
                                                            </td>
                                                            <td>
                                                            </td>
                                                            <td>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                &nbsp;</td>
                                                            <td>
                                                                <asp:RadioButtonList ID="lrbtn_graph" runat="server" 
                                RepeatDirection="Horizontal">
                                                                    <asp:ListItem Selected="True">PieChart</asp:ListItem>
                                                                    <asp:ListItem>BarGraph</asp:ListItem>
                                                                    <asp:ListItem>LineGraph</asp:ListItem>
                                                                </asp:RadioButtonList>
                                                            </td>
                                                            <td>
                                                                &nbsp;</td>
                                                            <td>
                                                                &nbsp;</td>
                                                        </tr>
                                                        <tr>
                                                            <td align="right">
                                                                &nbsp;</td>
                                                            <td align="left">
                                                                &nbsp;</td>
                                                            <td align="left">
                                                                &nbsp;</td>
                                                            <td align="left">
                                                                &nbsp;</td>
                                                        </tr>
                                                        <tr>
                                                            <td align="right">
                                                                &nbsp;</td>
                                                            <td align="left">
                                                                <asp:Button ID="btn_Submit" runat="server"
                                onclick="btn_Submit_Click" Text="GO" Width="75px" CssClass="button" />
                                                                &nbsp;&nbsp;&nbsp;
                                                                <input ID="btn_Close" class="button" Width="75px" 
                                onclick="window.self.close();"  type="button" value="Close" 
                                onclick="return btn_Close_onclick()" />
                                                            </td>
                                                            <td align="left">
                                                                &nbsp;</td>
                                                            <td align="left">
                                                                &nbsp;</td>
                                                        </tr>
                                                        <tr>
                                                            <td class="style1">
                                                                </td>
                                                            <td align="left" class="style1">
                                                                </td>
                                                            <td align="left" class="style1">
                                                                </td>
                                                            <td align="left" class="style1">
                                                                </td>
                                                        </tr>
                                                        <tr>
                                                            <td align="center" colspan="4">
                                                                <%--<CR:CrystalReportViewer ID="CrystalReportViewer2" runat="server" 
                                                                    AutoDataBind="true" EnableDatabaseLogonPrompt="False" />--%>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="4" align="center">
                                                                <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                                                    <ContentTemplate>
                                                                        <CR:CrystalReportViewer ID="CrystalReportViewer1" runat="server" AutoDataBind="true" 
    HasCrystalLogo="False" HasDrillUpButton="False" HasGotoPageButton="False" 
            HasPageNavigationButtons="False" HasSearchButton="False" 
            HasToggleGroupTreeButton="False" HasViewList="False" HasZoomFactorList="False" 
            Height="50px" Width="350px" BorderColor="#336699" 
                        BorderStyle="Double" EnableDatabaseLogonPrompt="False"  DisplayGroupTree="False" oninit="CrystalReportViewer1_Init" 
                                                                            ToolbarStyle-CssClass="cr_width" EnableDrillDown="False" 
                                                                            EnableParameterPrompt="False"  />
                                                                    </ContentTemplate>
                                                                    <Triggers >
                                                                        <asp:PostBackTrigger  ControlID="CrystalReportViewer1"/>
                                                                    </Triggers>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan="4">
                                                                &nbsp;</td>
                                                        </tr>
                                                    </table>
                                                </div>
                                            </td>
                                        </tr>
                                    </table>
                                </ContentTemplate><Triggers><asp:PostBackTrigger ControlID="ddl_Report" /></Triggers>
                            </asp:UpdatePanel>
    
    </div>
               
    </form>
</body>
</html>
