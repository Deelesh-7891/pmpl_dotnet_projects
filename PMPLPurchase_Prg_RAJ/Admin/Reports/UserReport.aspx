<%@ Page Language="C#" AutoEventWireup="true" CodeFile="UserReport.aspx.cs" Inherits="Admin_Reports_UserReport" Title="User Details" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Inventory Report</title>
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
</head>
<body>
<div class="tblBorder">User&nbsp; Report</div>
    <form id="form1" runat="server">
    <div>    
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" >
        <ContentTemplate>
    <table align="center" cellpadding="0" cellspacing="0" width="100%">
       <%-- <tr>
            <td bgcolor="#336699" class="tblBorder">User&nbsp; Report</td>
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
                        <td  class="style5">
                            User Name:</td>
                        <td class="style5">
                            <asp:TextBox ID="txt_SearchName" runat="server" AutoPostBack="True" 
                                MaxLength="150" ontextchanged="txt_SearchName_TextChanged" Width="150px"></asp:TextBox>
                            <cc1:AutoCompleteExtender ID="txt_SearchName_AutoCompleteExtender" 
                                runat="server" CompletionInterval="50" 
                                CompletionListHighlightedItemCssClass="HighlightRow" 
                                CompletionListItemCssClass="AutoSearchItem" DelimiterCharacters="" 
                                Enabled="True" MinimumPrefixLength="1" ServiceMethod="GetUserList" 
                                ServicePath="~/wsHelpDesk.asmx" TargetControlID="txt_SearchName">
                            </cc1:AutoCompleteExtender>
                        </td>
                        <td class="style5" colspan="2">
                            Designation:</td>
                        <td class="style5"><asp:DropDownList ID="ddl_Designation" runat="server" Width="150px">
                            </asp:DropDownList></td>
                    </tr>
                    <tr>
                        <td class="style5" >
                            Department:</td>
                        <td class="style5" colspan="2">
                            <asp:DropDownList ID="ddl_Department" runat="server" Width="150px">
                            </asp:DropDownList>
                        </td>
                        <td class="style5">
                            Location:</td>
                        <td class="style5"><asp:DropDownList ID="ddl_Location" runat="server" Width="150px">
                            </asp:DropDownList></td>
                    </tr>
                    <tr>
                        <td class="style5">
                            Role:</td>
                        <td class="style5"><asp:DropDownList ID="ddl_Role" runat="server" Width="150px">
                            </asp:DropDownList></td>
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
                                type="button" value="Close" onclick="return btn_Close_onclick()" /> </td>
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
                    Width="100%">
                    <Columns>
                        <asp:BoundField DataField="SrNo" HeaderText="S No." />
                        <asp:BoundField DataField="LoginName" HeaderText="Login Name" />
                        <asp:BoundField DataField="RoleName" HeaderText="Role" />
                        <asp:BoundField DataField="EmpCode" HeaderText="Code" />
                        <asp:BoundField DataField="FullName" HeaderText="Employee" />
                        <asp:BoundField DataField="DesigName" HeaderText="Designation" />
                        <asp:BoundField DataField="DeptName" HeaderText="Department" />
                        <asp:BoundField DataField="Mobile" HeaderText="Mobile No" />
                        <asp:BoundField DataField="ContactNo" HeaderText="Contact No" />
                        <asp:BoundField DataField="Extn" HeaderText="Extn" />
                        <asp:BoundField DataField="EmailID" HeaderText="Email ID" />
                        <asp:BoundField DataField="Other" HeaderText="Other No" />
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
            <td align="center" >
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
