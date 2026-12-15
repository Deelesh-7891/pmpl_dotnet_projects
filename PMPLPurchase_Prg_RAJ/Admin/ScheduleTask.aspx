<%@ Page Language="C#" MasterPageFile="~/Admin/AdminPage.master" AutoEventWireup="true" CodeFile="ScheduleTask.aspx.cs" Inherits="Admin_ScheduleTask" Title="Schedule Task" %>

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
        $('#<%= txt_SchStartDate.ClientID %>').datepick({ dateFormat: 'dd/mm/yyyy' });
        $('#<%= txt_SchEndDate.ClientID %>').datepick({ dateFormat: 'dd/mm/yyyy' });
        });


        function load() {

            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequest);

        }

        function EndRequest() {

            $(function() {

            $('#<%= txt_SchStartDate.ClientID %>').datepick({ dateFormat: 'dd/mm/yyyy' });
            $('#<%= txt_SchEndDate.ClientID %>').datepick({ dateFormat: 'dd/mm/yyyy' });

            });

        }

        
        
    </script>
    
    
    </asp:Content>
<%--<asp:Content ID="Content2" ContentPlaceHolderID="cphAdminLeft" Runat="Server">
</asp:Content>--%>
<asp:Content ID="Content3" ContentPlaceHolderID="cphAdmin" Runat="Server">
    <asp:UpdatePanel ID="upt1" runat="server"><ContentTemplate>
    <script type="text/javascript" language="javascript">
        Sys.Application.add_load(load);

            </script>
    <div>
    <table style="width:100%; border-color:#CEE3F6; border-width:2px; border-style:solid" 
        class="text-font" align="right">
        <tr>
            <td height="20px" align="left" bgcolor="#D8D8D8" colspan="2"><strong>Schedule Task</strong></td>
        </tr>
        <tr>
            <td align="right">
                Title:</td>
            <td align="left" width="95%">
                        <asp:TextBox ID="txt_Title" runat="server" MaxLength="50" Width="500px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfv_Title" runat="server" ControlToValidate="txt_Title"
                                    Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                                                        </td>
        </tr>
        <tr>
            <td align="right" valign="top">
                Description:</td>
            <td align="left" valign="top">
               
                        <asp:TextBox ID="txt_Desc" runat="server" MaxLength="1000" 
                    SkinID="TxtMulti_Rem" TextMode="MultiLine"></asp:TextBox>
               
                        (Mandatory)</td>
        </tr>
        <tr>
            <td align="right" width="20%">
                &nbsp;</td>
            <td align="left">
               
                &nbsp;</td>
        </tr>
        <tr>
            <td align="right" width="20%" colspan="2">
                <table style="width:100%;" class="text-font" align="left">
                    <tr>
                        <td>
                        <table style="width:100%; border-color:#CEE3F6; border-width:2px; border-style:solid" class="text-font">
                    <tr>
                        <td colspan="2" height="20px" align="left" bgcolor="#A9D0F5"><strong>Schedule Start</strong></td>
                    </tr>
                    <tr>
                        <td align="right" width="20%">
                            &nbsp;Start Date:</td>
                        <td align="left">
                        <asp:TextBox ID="txt_SchStartDate"  runat="server" MaxLength="50"></asp:TextBox>
                        <img ID="img_StartDate" runat="server" visible="false"
                                    alt="" src="~/images/Calendar1.jpg" /><asp:RequiredFieldValidator 
                                ID="rfv_stdate" runat="server" ControlToValidate="txt_SchStartDate"
                                    Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td align="right" width="20%">
                            &nbsp;Start Time:</td>
                        <td align="left">
                            <table style="width:100%;" class="text-font" align="left">
                                <tr>
                                    <td width="15%">
                                    <asp:DropDownList ID="ddl_StHr" runat="server" Width="45px">
                                    </asp:DropDownList>
                                    &nbsp;(Hrs)</td>
                                    <td>
                                    <asp:DropDownList ID="ddl_StMin" runat="server" Width="45px">
                                    </asp:DropDownList>
                                    &nbsp;(Min)</td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
                    </tr>
                </table>
                        </td>
                        <td>
                        <table style="width:100%; border-color:#CEE3F6; border-width:2px; border-style:solid" class="text-font">
                        <tr>
                            <td colspan="2" height="20px" align="left" bgcolor="#A9D0F5"><strong>Schedule End</strong></td>
                        </tr>
                        <tr>
                            <td align="right" width="20%">
                                &nbsp;End Date:</td>
                            <td align="left">
                                <asp:TextBox ID="txt_SchEndDate" runat="server" MaxLength="50"></asp:TextBox>
                        <img ID="img_EndDate" runat="server"  visible="false" 
                                    alt="" src="~/images/Calendar1.jpg" /><asp:RequiredFieldValidator 
                                    ID="rfv_Enddate" runat="server" ControlToValidate="txt_SchEndDate"
                                    Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                                <asp:CustomValidator ID="CV_Enddate" runat="server" 
                                    onservervalidate="CV_Enddate_ServerValidate1" ></asp:CustomValidator>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" width="20%">Start Time:</td>
                            <td align="left">
                                <table style="width:100%;" class="text-font" align="left">
                                    <tr>
                                        <td width="15%">
                                        <asp:DropDownList ID="ddl_EndHr" runat="server" Width="45px">
                                        </asp:DropDownList>
                                        &nbsp;(Hrs)</td>
                                        <td>
                                        <asp:DropDownList ID="ddl_EndMin" runat="server" Width="45px">
                                        </asp:DropDownList>
                                        &nbsp;(Min)</td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                &nbsp;</td>
                            <td>
                                &nbsp;</td>
                        </tr>
                    </table>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <table class="text-font" 
                                style="width:100%; border-color:#CEE3F6; border-width:2px; border-style:solid">
                                <tr>
                                    <td align="left" bgcolor="#A9D0F5" colspan="4" height="20px">
                                        <strong>Schedule Details</strong></td>
                                </tr>
                                <tr>
                                    <td align="right">
                                        Task Period:</td>
                                    <td align="left">
                                        <asp:DropDownList ID="ddl_taskPeriod" runat="server" Width="129px" 
                                            AutoPostBack="True" 
                                            onselectedindexchanged="ddl_taskPeriod_SelectedIndexChanged">
                                            <asp:ListItem>Daily</asp:ListItem>
                                            <asp:ListItem>Weekly</asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfv_tech0" runat="server" 
                                            ControlToValidate="ddl_Technitian" Display="Dynamic" ErrorMessage="*" 
                                            InitialValue="0"></asp:RequiredFieldValidator>
                                    </td>
                                    <td align="right" valign="top">
                                        :</td>
                                    <td align="left">
                                        &nbsp;</td>
                                </tr>
                                <tr>
                                    <td align="right" valign="top">
                                        Working Days:</td>
                                    <td align="left" colspan="3" valign="top">
                                        <asp:CheckBox ID="chk_Monday" runat="server" Text="Monday" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        &nbsp;</td>
                                    <td>
                                        <asp:CheckBox ID="chk_Tuesday" runat="server" Text="Tuesday" />
                                    </td>
                                    <td>
                                        &nbsp;</td>
                                    <td>
                                        &nbsp;</td>
                                </tr>
                                <tr>
                                    <td>
                                        &nbsp;</td>
                                    <td>
                                        <asp:CheckBox ID="chk_wednesday" runat="server" Text="Wednesday" />
                                    </td>
                                    <td>
                                        &nbsp;</td>
                                    <td>
                                        &nbsp;</td>
                                </tr>
                                <tr>
                                    <td>
                                        &nbsp;</td>
                                    <td>
                                        <asp:CheckBox ID="chk_Thursday" runat="server" Text="Thursday" />
                                    </td>
                                    <td>
                                        &nbsp;</td>
                                    <td>
                                        &nbsp;</td>
                                </tr>
                                <tr>
                                    <td>
                                        &nbsp;</td>
                                    <td>
                                        <asp:CheckBox ID="chk_Friday" runat="server" Text="Friday" />
                                    </td>
                                    <td>
                                        &nbsp;</td>
                                    <td>
                                        &nbsp;</td>
                                </tr>
                                <tr>
                                    <td>
                                        &nbsp;</td>
                                    <td>
                                        <asp:CheckBox ID="chk_Saturday" runat="server" Text="Saturday" />
                                    </td>
                                    <td>
                                        &nbsp;</td>
                                    <td>
                                        &nbsp;</td>
                                </tr>
                                <tr>
                                    <td>
                                        &nbsp;</td>
                                    <td>
                                        &nbsp;</td>
                                    <td>
                                        &nbsp;</td>
                                    <td>
                                        &nbsp;</td>
                                </tr>
                                <tr>
                                    <td>
                                        &nbsp;</td>
                                    <td>
                                        &nbsp;</td>
                                    <td>
                                        &nbsp;</td>
                                    <td>
                                        &nbsp;</td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td align="right" width="20%">
                &nbsp;</td>
            <td align="left">
               
                &nbsp;</td>
        </tr>
        <tr>
            <td align="right" width="20%">
                &nbsp;</td>
            <td align="left">
               
                &nbsp;</td>
        </tr>
        <tr>
            <td align="right" width="20%" colspan="2">
                <table style="width:100%; border-color:#CEE3F6; border-width:2px; border-style:solid" class="text-font">
                    <tr>
                        <td height="20px" align="left" bgcolor="#A9D0F5" colspan="4"><strong>Other Details</strong></td>
                    </tr>
                    <tr>
                        <td align="right">
                            Technitian:</td>
                        <td align="left">
                            <asp:DropDownList ID="ddl_Technitian" runat="server" Width="200px">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfv_tech" runat="server" 
                                ControlToValidate="ddl_Technitian" Display="Dynamic" ErrorMessage="*" 
                                InitialValue="0"></asp:RequiredFieldValidator>
                        </td>
                        <td align="right">
                            Schedule Status:</td>
                        <td>
                            <asp:DropDownList ID="ddl_SchStatus" runat="server" Width="129px">
                                <asp:ListItem>Open</asp:ListItem>
                                <asp:ListItem>Close</asp:ListItem>
                                <asp:ListItem>OnHold</asp:ListItem>
                                <asp:ListItem>Resolved</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td align="right" valign="top">
                            Comments:</td>
                        <td align="left" colspan="3" valign="top">
               
                        <asp:TextBox ID="txt_Comment" runat="server" MaxLength="1000" 
                    SkinID="TxtMulti_Rem" TextMode="MultiLine"></asp:TextBox>
               
                            (Mandatory)</td>
                    </tr>
                    </table>
            </td>
        </tr>
        <tr>
            <td align="right" width="20%">
                &nbsp;</td>
            <td align="left">
               
                &nbsp;</td>
        </tr>
        <tr>
            <td align="center" width="20%" colspan="2">
                <asp:Label ID="lbl_Msg" runat="server" SkinID="RedLableSkin"></asp:Label>
                        </td>
        </tr>
        <tr>
            <td align="center" height="40px" bgcolor="#FBEFF5" colspan="2">
                        <asp:LinkButton ID="lbtn_add" runat="server" BorderStyle="None" 
                            CssClass="lnkSubmit" onclick="lbtn_add_Click">Submit</asp:LinkButton>
                        &nbsp;&nbsp;&nbsp;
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

