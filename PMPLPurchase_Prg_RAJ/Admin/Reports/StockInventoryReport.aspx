<%@ Page Language="C#" AutoEventWireup="true" CodeFile="StockInventoryReport.aspx.cs" Inherits="Admin_Reports_StockInventoryReport" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="cc1" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Inventory Report</title>
        <link media="screen" href= "../../Css/dhtmlcalendar.css" rel="stylesheet" />
    <link href= "../../Css/Utility.css" rel="stylesheet" type="text/css" />
    <script src= "../../js/dhtmlcalendar.js" type="text/javascript"></script>
    <script type="text/javascript" src="../../jScripts/Utility.js"></script>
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
  <div class="tblBorder">Stock&nbsp; Inventory&nbsp; Report</div>
    <form id="form1" runat="server">
    <div>    
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" >
        <ContentTemplate>
    <table align="center" cellpadding="0" cellspacing="0" width="100%">
        <%--<tr>
            <td bgcolor="#336699" class="tblBorder">Stock&nbsp; Inventory&nbsp; Report</td>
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
                        <td align="right" class="style5">
                            &nbsp;</td>
                        <td class="style5" colspan="4">
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td align="right" class="style5">
                            Item Name:</td>
                        <td class="style5">
                            <asp:TextBox ID="txt_ItemName" runat="server" AutoPostBack="True" 
                                MaxLength="100" OnTextChanged="txt_ItemName_TextChanged" Width="150px" 
                                Wrap="False"></asp:TextBox>
                            <cc1:AutoCompleteExtender ID="txt_ItemName_AutoCompleteExtender" runat="server" 
                                CompletionInterval="50" CompletionListHighlightedItemCssClass="HighlightRow" 
                                CompletionListItemCssClass="AutoSearchItem" DelimiterCharacters="" 
                                Enabled="True" FirstRowSelected="True" MinimumPrefixLength="1" 
                                ServiceMethod="GetItemName" ServicePath="~/wsHelpDesk.asmx" 
                                TargetControlID="txt_ItemName">
                            </cc1:AutoCompleteExtender>
                        </td>
                        <td class="style5" colspan="2">
                            Item Code:</td>
                        <td class="style5"><asp:TextBox ID="txt_ItemCode" runat="server" AutoPostBack="True" 
                                MaxLength="50" Width="150px"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td align="right" class="style5">
                            Items Group:</td>
                        <td class="style5" colspan="2">
                            <asp:DropDownList ID="ddl_ItemGroup" runat="server" Width="150px" 
                                AutoPostBack="True">
                            </asp:DropDownList>
                        </td>
                        <td class="style5">
                            Location:</td>
                        <td class="style5"><asp:DropDownList ID="ddl_Location" runat="server" AutoPostBack="True" 
                                onselectedindexchanged="ddl_Location_SelectedIndexChanged" Width="150px">
                            </asp:DropDownList></td>
                    </tr>
                    <tr>
                        <td align="right" class="style5">
                            Store:</td>
                        <td class="style5" colspan="4">
                            <asp:DropDownList ID="ddl_Store" runat="server" Width="150px">
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td class="style5">
                            &nbsp;</td>
                        <td class="style5" colspan="4">
                            <asp:Label ID="lbl_Status" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="center" class="style5" colspan="5">
                            <asp:Button ID="btn_Submit" runat="server" CssClass="ButtonRefresh" 
                                onclick="btn_Submit_Click" Text="GO" Width="75px" />
                            &nbsp;&nbsp;&nbsp;&nbsp;<input ID="btn_Close" class="ButtonRefresh" onclick="window.self.close();" 
                              type="button" value="Close" onclick="return btn_Close_onclick()" /></td>
                    </tr>
                    <tr>
                        <td align="right">
                            &nbsp;</td>
                        <td align="left" class="style5" colspan="4">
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
                    HeaderStyle-BorderColor="Gray" ShowFooter="True" 
                    Width="100%" onrowcreated="gdv_Report_RowCreated" 
                    onrowdatabound="gdv_Report_RowDataBound" 
                    onpageindexchanging="gdv_Report_PageIndexChanging" 
                    onselectedindexchanged="gdv_Report_SelectedIndexChanged" 
                    EmptyDataText="No Record was found">
                    <Columns>
                        <asp:BoundField DataField="SrNo" HeaderText="SrNo">
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:BoundField>
                        <asp:BoundField DataField="InventoryNo" HeaderText="Inventory No" 
                                    SortExpression="InventoryNo" >
                                    <ItemStyle HorizontalAlign="Center" />
                        </asp:BoundField>
                        <asp:BoundField DataField="ItemGroup" HeaderText="Item Group">
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:BoundField>
                        <asp:TemplateField HeaderText="Item Code" SortExpression="ItemCode">
                              <ItemTemplate>
                                 <asp:HyperLink ID="hlnk_ItemCode" runat="server" Text='<%# Eval("ItemCode") %>' 
                                      ForeColor="Blue"></asp:HyperLink>
                                 </ItemTemplate>
                              <ItemStyle HorizontalAlign="Center" />
                         </asp:TemplateField>
                        <%--<asp:BoundField DataField="ItemCode" HeaderText="Item Code">
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:BoundField>--%>
                        <asp:BoundField DataField="ItemName" HeaderText="Item Name" >
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:BoundField>
                        <asp:BoundField DataField="LocName" HeaderText="Location Name">
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:BoundField>
                        <asp:BoundField DataField="StoreName" HeaderText="Store Name">
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:BoundField>
                        <asp:BoundField DataField="BalanceQty" HeaderText="Quantity">
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:BoundField>
                        <asp:BoundField DataField="ManageBySerNo" HeaderText="ManageBy Serial No">
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:BoundField>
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
