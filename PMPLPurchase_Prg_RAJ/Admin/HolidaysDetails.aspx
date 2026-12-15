<%@ Page Language="C#" MasterPageFile="~/Admin/AdminPage.master" AutoEventWireup="true" CodeFile="HolidaysDetails.aspx.cs" Inherits="Admin_HolidaysDetails" Title="Admin: Holidays Details" %>
<%--<%@ Register Src="~/Admin/UserControls/ucAdmin.ascx" TagPrefix="my" TagName="uc" %>
--%>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

<script src="http://ajax.microsoft.com/ajax/jquery/jquery-1.4.2.min.js" type="text/javascript"></script>
<script src="../js/jquery.datepick.js" type="text/javascript"></script>
    <link href="../styles/jquery.datepick.css" rel="stylesheet" type="text/css" />
    <link href="../styles/style.css" rel="stylesheet" type="text/css" />


    <link media="screen" href="../Css/dhtmlcalendar.css" rel="stylesheet" />  
    <script src="../js/dhtmlcalendar.js" type="text/javascript"></script>
    <script src="../js/calendar.js" type="text/javascript"></script>
    <script type="text/javascript">
    function SelectAll(id)
      {
           var frm = document.forms[0];
            
            for (i=0;i<frm.elements.length;i++)
            {
                if (frm.elements[i].type == "checkbox")
                {
                   frm.elements[i].checked = document.getElementById(id).checked;
                }
            }
        }
        
        function ConfirmDelete()
        {
            var confirmed = window.confirm("Some Records may not be deleted due to in Use ?");
            return(confirmed);
        }
</script>

<script type="text/javascript">

        $(function() {
        $('#<%= txt_Date.ClientID %>').datepick({ dateFormat: 'dd/mm/yyyy' });
        });


        function load() {

            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequest);

        }

        function EndRequest() {

            $(function() {

            $('#<%= txt_Date.ClientID %>').datepick({ dateFormat: 'dd/mm/yyyy' });

            });

        }

        
        
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphAdmin" Runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
    <ContentTemplate>
    <script type="text/javascript" language="javascript">
        Sys.Application.add_load(load);

            </script>
        <div>
            <fieldset id="fldSetAddUpdate" runat="server">
             <legend class="Literal-text"><asp:Literal ID="ltl_Head" Text="Add Holidays" runat="server"/></legend>               
            <table style="width:100%;" class="text-font" bgcolor="#E8E8E8">
                <tr>
                    <td align="right" height="10px" width="40%">
                        </td>
                    <td>
                        </td>
                </tr>
                <tr>
                    <td align="right" height="10px" width="40%">
                        Location:</td>
                    <td>
                        <asp:DropDownList ID="ddl_Location" runat="server">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfv_Location" runat="server" 
                            ControlToValidate="ddl_Location" ErrorMessage="*" InitialValue="0"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td align="right" height="10px" width="40%">
                        Date:</td>
                    <td>
                        <asp:TextBox ID="txt_Date" runat="server" style="width :90px"></asp:TextBox>
                        <img ID="img_Date" runat="server" alt="" src="~/images/Calendar1.jpg" 
                            visible="False" /><asp:RequiredFieldValidator ID="rfv_Date" runat="server" 
                            ControlToValidate="txt_Date" ErrorMessage="*"></asp:RequiredFieldValidator></td>
                </tr>
                <tr>
                    <td align="right">
                        Holiday Description:</td>
                    <td>
                        <asp:TextBox ID="txt_HolidayDesc" runat="server" MaxLength="60"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfv_HolidayDesc" 
                            runat="server" ControlToValidate="txt_HolidayDesc" ErrorMessage="*"></asp:RequiredFieldValidator>
                                            </td>
                </tr>
                <tr>
                    <td align="right">
                        Is Recurring</td>
                    <td>
                        <asp:CheckBox ID="chk_ISRec" runat="server" />
                    </td>
                </tr>
                <tr>
                    <td align="right">
                        </td>
                    <td>
                        </td>
                </tr>
                <tr>
                    <td align="right">
                        </td>
                    <td align="left">
                        <asp:LinkButton ID="lbtn_add" runat="server" onclick="lbtn_add_Click" 
                            BorderStyle="None" CssClass="lnkSubmit">Add</asp:LinkButton>
                        &nbsp;&nbsp;<asp:LinkButton ID="lbtn_update" runat="server" 
                            onclick="lbtn_update_Click" BorderStyle="None" CssClass="lnkSubmit">Update</asp:LinkButton>&nbsp;&nbsp;<asp:LinkButton ID="lbtn_cancel" runat="server" CausesValidation="False" 
                            onclick="lbtn_cancel_Click" BorderStyle="None" CssClass="lnkSubmit">Cancel</asp:LinkButton></td>
                </tr>
                <tr>
                    <td>
                        </td>
                    <td>
                        &nbsp;</td>
                </tr>
            </table>
            </fieldset>
            <table style="width:100%;" class="text-font">
                <tr>
                    <td align="center" height="20px">
                        <asp:Label ID="lbl_Msg" runat="server" SkinID="RedLableSkin"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        &nbsp;<asp:LinkButton ID="lbtn_NewHoliday" runat="server" CausesValidation="False" 
                            CssClass="New-Button" Height="20px" onclick="lbtn_NewHoliday_Click" 
                            Width="90px">&nbsp;&nbsp;&nbsp;New Holiday</asp:LinkButton>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:LinkButton ID="lbtn_DeleteHoliday" runat="server" CssClass="New-Button" 
                            Height="20px" onclick="lbtn_DeleteHoliday_Click" Width="80px">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Delete</asp:LinkButton></td>
                </tr>
                <tr>
                    <td height="20px" align="center" bgcolor="#CCCCFF"><strong>List of Holidays</strong></td>
                </tr>
                <tr>
                    <td height="5px" align="left"></td>
                </tr>
                <tr>
                    <td>
                        <asp:GridView ID="gv_Holiday" runat="server" AllowPaging="True" 
                            AllowSorting="True" AutoGenerateColumns="False" CellPadding="4" 
                            DataKeyNames="HoliID" 
                            onpageindexchanging="gv_Holiday_PageIndexChanging" 
                            onrowcreated="gv_Holiday_RowCreated" onrowdatabound="gv_Holiday_RowDataBound" 
                            onrowdeleting="gv_Holiday_RowDeleting" 
                            onselectedindexchanged="gv_Holiday_SelectedIndexChanged" Width="100%" 
                            PageSize="25">
                            <RowStyle Height="20px" HorizontalAlign="Left" />
                            <Columns>
                               <asp:TemplateField HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <HeaderTemplate>
                                    <asp:CheckBox ID="chk" runat="server" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chk" runat="server" />
                                </ItemTemplate>
                                   <HeaderStyle HorizontalAlign="Center" />
                                   <ItemStyle HorizontalAlign="Center" />
                              </asp:TemplateField>
                                <asp:BoundField DataField="HoliID" HeaderText="HoliID" />
                                <asp:BoundField DataField="HDate" HeaderText="Date" />
                                <asp:BoundField DataField="HDesc" HeaderText="Description" InsertVisible="False" 
                                    ReadOnly="True" />
                                <asp:BoundField DataField="IsRecurring" HeaderText="IS Recurring" />
                                <asp:BoundField DataField="LocName" HeaderText="Location" />
                                <asp:BoundField DataField="Status" HeaderText="Status" />
                                <asp:ButtonField CommandName="Select" Text="Edit" />
                                <asp:ButtonField CommandName="Delete" Text="Delete" />
                                <asp:ButtonField CommandName="Delete" Text="Put In" >
                                    <ItemStyle Width="40px" />
                                </asp:ButtonField>
                            </Columns>
                            <PagerStyle Font-Bold="True" HorizontalAlign="Center" />
                            <HeaderStyle HorizontalAlign="Left" />
                            <AlternatingRowStyle Height="20px" />
                        </asp:GridView>
                    </td>
                </tr>
                <tr>
                    <td>
                        &nbsp;</td>
                </tr>
            </table>
        </div>
    </ContentTemplate>
</asp:UpdatePanel>
</asp:Content>
<%--<asp:Content ID="Content3" ContentPlaceHolderID="cphAdminLeft" Runat="Server">

    <my:uc ID="uc1" runat="server" />

</asp:Content>--%>