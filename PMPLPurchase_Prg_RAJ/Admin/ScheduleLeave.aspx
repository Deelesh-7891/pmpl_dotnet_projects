<%@ Page Language="C#" MasterPageFile="~/Admin/AdminPage.master" AutoEventWireup="true" CodeFile="ScheduleLeave.aspx.cs" Inherits="Admin_ScheduleLeave" Title="Schedule Leave" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

<script src="http://ajax.microsoft.com/ajax/jquery/jquery-1.4.2.min.js" type="text/javascript"></script>
<script src="../js/jquery.datepick.js" type="text/javascript"></script>
    <link href="../styles/jquery.datepick.css" rel="stylesheet" type="text/css" />
    <link href="../styles/style.css" rel="stylesheet" type="text/css" />


    <link href="../Css/dhtmlcalendar.css" rel="stylesheet" type="text/css" />
    <link href="../Css/Utility.css" rel="stylesheet" type="text/css" />
    <script src="../js/dhtmlcalendar.js" type="text/javascript"></script>
    
    <script type="text/javascript">

        $(function() {
        $('#<%= txt_LeaveFrom.ClientID %>').datepick({ dateFormat: 'dd/mm/yyyy' });
        $('#<%= txt_LeaveTo.ClientID %>').datepick({ dateFormat: 'dd/mm/yyyy' });
        });


        function load() {

            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequest);

        }

        function EndRequest() {

            $(function() {

            $('#<%= txt_LeaveFrom.ClientID %>').datepick({ dateFormat: 'dd/mm/yyyy' });
            $('#<%= txt_LeaveTo.ClientID %>').datepick({ dateFormat: 'dd/mm/yyyy' });

            });

        }

        
        
    </script>
    
</asp:Content>
<%--<asp:Content ID="Content2" ContentPlaceHolderID="cphAdminLeft" Runat="Server">
</asp:Content>--%>
<asp:Content ID="Content3" ContentPlaceHolderID="cphAdmin" Runat="Server">
<asp:UpdatePanel ID="ud1" runat="server"><ContentTemplate>
<script type="text/javascript" language="javascript">
    Sys.Application.add_load(load);

            </script>
    <div>
    <table style="width:100%; border-color:#CEE3F6; border-width:2px; border-style:solid" class="text-font">
        <tr>
            <td colspan="2" height="20px" align="left" bgcolor="#D8D8D8"><strong>Leave Schedule</strong></td>
        </tr>
        <tr>
            <td align="right" width="25%">
                Technitian:</td>
            <td align="left">
                        <asp:DropDownList ID="ddl_Technitian" runat="server" Width="150px">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfv_tec" runat="server" 
                            ControlToValidate="ddl_Technitian" Display="Dynamic" ErrorMessage="*" 
                            InitialValue="0"></asp:RequiredFieldValidator>
                            </td>
        </tr>
        <tr>
            <td align="right" width="20%">
                Leave Type:</td>
            <td align="left">
                        <asp:TextBox ID="txt_LeaveType" runat="server" MaxLength="50"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_leavetype" runat="server" 
                            ControlToValidate="txt_LeaveType" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </td>
        </tr>
        <tr>
            <td align="right" width="20%">
                Leave From:</td>
            <td align="left">
                        <asp:TextBox ID="txt_LeaveFrom" runat="server" MaxLength="50"></asp:TextBox>
                        <img ID="img_LeaveFr" runat="server" 
                                 visible="false"    alt="" src="~/images/Calendar1.jpg" /><asp:RequiredFieldValidator 
                            ID="rfv_leavefr" runat="server" 
                            ControlToValidate="txt_LeaveFrom" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </td>
        </tr>
        <tr>
            <td align="right" width="20%">
                Leave To:</td>
            <td align="left">
                        <asp:TextBox ID="txt_LeaveTo" runat="server" MaxLength="50"></asp:TextBox>
                        <img ID="img_LeaveTo" runat="server" 
                                    alt="" visible="false" src="~/images/Calendar1.jpg" /><asp:RequiredFieldValidator 
                            ID="rfv_leaveTo" runat="server" 
                            ControlToValidate="txt_LeaveTo" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                        <asp:CustomValidator ID="CV_Enddate" runat="server" 
                            onservervalidate="CV_Enddate_ServerValidate1"></asp:CustomValidator>
                        </td>
        </tr>
        <tr>
            <td align="right" width="20%">
                Comments:</td>
            <td align="left">
                        <asp:TextBox ID="txt_Comment" runat="server" MaxLength="1000" 
                    SkinID="TxtMulti_Rem" TextMode="MultiLine"></asp:TextBox>
                        </td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td align="center" colspan="2">
                <asp:Label ID="lbl_Msg" runat="server"></asp:Label>
                        </td>
        </tr>
        <tr>
            <td colspan="2" align="center" height="40px" bgcolor="#FBEFF5">
                        <asp:LinkButton ID="lbtn_add" runat="server" BorderStyle="None" 
                            CssClass="lnkSubmit" onclick="lbtn_add_Click">Submit</asp:LinkButton>
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:LinkButton ID="lbtn_cancel" runat="server" BorderStyle="None" 
                            CssClass="lnkSubmit" CausesValidation="False" onclick="lbtn_cancel_Click">Close</asp:LinkButton>
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
    </table>
</div>
</ContentTemplate></asp:UpdatePanel>
</asp:Content>

