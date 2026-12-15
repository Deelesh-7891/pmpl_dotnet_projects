<%@ Page Language="C#" AutoEventWireup="true" CodeFile="DashboardReportViewer.aspx.cs" Inherits="Admin_DashboardReportViewer" %>

<%@ Register assembly="CrystalDecisions.Web, Version=10.5.3700.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" namespace="CrystalDecisions.Web" tagprefix="CR" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Dashboard Report Viewer</title>
    <style type="text/css">
        .style1
        {
            width: 100%;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <table class="style1">
                    <tr>
                        <td colspan="3">
                            <asp:ScriptManager ID="ScriptManager1" runat="server">
                            </asp:ScriptManager>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;</td>
                        <td align="center">
                            <CR:CrystalReportViewer ID="CrystalReportViewer1" runat="server" 
                                AutoDataBind="true" BorderColor="#336699" BorderStyle="Double" 
                                DisplayGroupTree="False" EnableDatabaseLogonPrompt="False" 
                                EnableDrillDown="False" EnableParameterPrompt="False" HasCrystalLogo="False" 
                                HasDrillUpButton="False" HasGotoPageButton="False" 
                                HasPageNavigationButtons="False" HasSearchButton="False" 
                                HasToggleGroupTreeButton="False" HasViewList="False" HasZoomFactorList="False" 
                                Height="50px" ToolbarStyle-CssClass="cr_width" Width="350px" />
                        </td>
                        <td>
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td align="center" colspan="3">
                            &nbsp;</td>
                    </tr>
                </table>
            </ContentTemplate><Triggers><asp:PostBackTrigger ControlID="CrystalReportViewer1" /></Triggers>
        </asp:UpdatePanel>
    
    </div>
    </form>
</body>
</html>
