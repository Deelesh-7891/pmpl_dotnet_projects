<%@ Page Language="C#" MasterPageFile="~/Admin/AdminPage.master" AutoEventWireup="true" CodeFile="Home.aspx.cs" Inherits="Admin_Home" Title="HelpDesk - Home" %>
<%@ Register assembly="CrystalDecisions.Web, Version=10.5.3700.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" namespace="CrystalDecisions.Web" tagprefix="CR" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

    <link media="screen" href=  "../Css/dhtmlcalendar.css" rel="stylesheet" />
    <link href= "../css/Utility.css" rel="stylesheet" type="text/css" />
    <script src= "../js/dhtmlcalendar.js" type="text/javascript"></script>
    <script src=  "../js/JS_Utility.js" type="text/javascript">        
    function btn_Close_onclick() {
        }
</script> 

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphAdmin" Runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table width="100%" align="center">
                  <tr>
                    <td align="center">                       
                        <asp:Panel ID="pnl_Print" runat="server">
                            <%--<table align="center" width="100%">
                                <tr>
                                    <td align="left">
                                       <asp:RadioButtonList ID="RbtnLst_InvType" runat="server" AutoPostBack="True" 
                                            RepeatDirection="Horizontal" 
                                            onselectedindexchanged="RbtnLst_InvType_SelectedIndexChanged">
                                            <asp:ListItem Selected="True"> Pie Charts </asp:ListItem>
                                            <asp:ListItem> Bar Charts </asp:ListItem>
                                        </asp:RadioButtonList>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="center">
                                        <table width="98%">
                                            <tr>
                                                <td align="center" class="tdDashbpard">
                                                    <asp:Chart ID="ChAssignComp" runat="server" CssClass="tdDashbpardChart">
                                                        <Series>
                                                            <asp:Series Name="Series1">
                                                            </asp:Series>
                                                        </Series>
                                                        <ChartAreas>
                                                            <asp:ChartArea Name="ChartArea1">
                                                            </asp:ChartArea>
                                                        </ChartAreas>
                                                    </asp:Chart>
                                                    <br />
                                                    All Assign Complaints</td>
                                                <td align="center" class="tdDashbpard">
                                                    <asp:Chart ID="ChPlantWise" runat="server" CssClass="tdDashbpardChart">
                                                        <Series>
                                                            <asp:Series Name="Series1">
                                                            </asp:Series>
                                                        </Series>
                                                        <ChartAreas>
                                                            <asp:ChartArea Name="ChartArea1">
                                                            </asp:ChartArea>
                                                        </ChartAreas>
                                                    </asp:Chart>
                                                    <br />
                                                    Plant Wise Complaints</td>
                                            </tr>
                                            <tr>
                                                <td colspan="2" class="hrLine" height="10px"></td>
                                            </tr>
                                            <tr>
                                                <td class="tdDashbpard">
                                                    <asp:Chart ID="ChCatWise" runat="server" CssClass="tdDashbpardChart">
                                                        <Series>
                                                            <asp:Series Name="Series1">
                                                            </asp:Series>
                                                        </Series>
                                                        <ChartAreas>
                                                            <asp:ChartArea Name="ChartArea1">
                                                            </asp:ChartArea>
                                                        </ChartAreas>
                                                    </asp:Chart>
                                                    <br />
                                                    Category Wise Complaints</td>
                                                <td class="tdDashbpard">
                                                    <asp:Chart ID="ChCompStatus" runat="server" CssClass="tdDashbpardChart">
                                                        <Series>
                                                            <asp:Series Name="Series1">
                                                            </asp:Series>
                                                        </Series>
                                                        <ChartAreas>
                                                            <asp:ChartArea Name="ChartArea1">
                                                            </asp:ChartArea>
                                                        </ChartAreas>
                                                    </asp:Chart>
                                                    <br />
                                                    Complaints Status</td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>--%>
                        </asp:Panel>
                      </td>
                </tr>
                  <tr>
                      <td align="center">
                          &nbsp;</td>
                  </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
