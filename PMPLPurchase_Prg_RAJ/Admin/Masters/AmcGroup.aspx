<%@ Page Language="C#" MasterPageFile="~/Admin/Masters/AdminMaster.master" AutoEventWireup="true" CodeFile="AmcGroup.aspx.cs" Inherits="Admin_Masters_AmcGroup" Title="Admin: AMC GROUP"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

    <script src="http://ajax.microsoft.com/ajax/jquery/jquery-1.4.2.min.js" type="text/javascript"></script>
    <link href="../../styles/jquery.datepick.css" rel="stylesheet" type="text/css" />
    <link href="../../styles/style.css" rel="stylesheet" type="text/css" />
    <script src="../../js/jquery.datepick.js" type="text/javascript"></script>

 <link media="screen" href= "../../Css/dhtmlcalendar.css" rel="stylesheet" />
    <link href= "../../Css/Utility.css" rel="stylesheet" type="text/css" />
    <script src= "../../js/dhtmlcalendar.js" type="text/javascript"></script>
    <script src= "../../js/JS_Utility.js" type="text/javascript"></script>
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
            var confirmed = window.confirm("Some Records Deletion may not be possible due to in Use ?");
            return(confirmed);
        }
</script>

<script type="text/javascript">

    $(function() {
    $('#<%= txt_AMCFrom.ClientID %>').datepick({ dateFormat: 'dd/mm/yyyy' });
    $('#<%= txt_AMCTo.ClientID %>').datepick({ dateFormat: 'dd/mm/yyyy' });
    });


    function load() {

        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequest);

    }

    function EndRequest() {

        $(function() {

        $('#<%= txt_AMCFrom.ClientID %>').datepick({ dateFormat: 'dd/mm/yyyy' });
        $('#<%= txt_AMCTo.ClientID %>').datepick({ dateFormat: 'dd/mm/yyyy' });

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
                <legend id="ld" runat="server" class="Literal-text">Add AMC Group</legend>
            <table style="width:100%;" class="text-font" bgcolor="#E8E8E8">
                <tr>
                    <td align="right" height="10px">
                        </td>
                    <td colspan="2">
                        </td>
                </tr>
                <tr>
                    <td align="right" width="40%">
                        Group Code:</td>
                    <td colspan="2">
                        <asp:TextBox ID="txt_AMCGr" runat="server" MaxLength="50" Width="200px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_AMCGR" runat="server" 
                            ControlToValidate="txt_AMCGr" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                                            </td>
                </tr>
                <tr>
                    <td align="right" width="40%">
                        Vendor:</td>
                    <td colspan="2">
                        <asp:DropDownList ID="ddl_Vendor" runat="server">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfv_Vendor" runat="server" 
                            ControlToValidate="ddl_Vendor" Display="Dynamic" ErrorMessage="*" 
                            InitialValue="0"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td align="right" width="40%">
                        Service Agreement ID:</td>
                    <td colspan="2">
                        <asp:TextBox ID="txt_SAID" runat="server" MaxLength="20"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_SAID" runat="server" 
                            ControlToValidate="txt_SAID" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td align="right">
                        AMC From:</td>
                    <td width="20%">
                        <asp:TextBox ID="txt_AMCFrom" runat="server"></asp:TextBox>
                        <img ID="img_DateFrom" runat="server" visible="false" alt="" src="~/images/Calendar1.jpg" /><asp:RequiredFieldValidator 
                            ID="rfv_AMCFrom" runat="server" ControlToValidate="txt_AMCFrom" 
                            Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                        :</td>
                    <td align="left">
                        AMC&nbsp; TO<asp:TextBox ID="txt_AMCTo" runat="server"></asp:TextBox>
                        <img ID="img_DateTo" runat="server" visible="false" alt="" src="~/images/Calendar1.jpg" /><asp:RequiredFieldValidator 
                            ID="rfv_AMCTO" runat="server" ControlToValidate="txt_AMCTo" Display="Dynamic" 
                            ErrorMessage="*"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td align="right" height="10px">
                        </td>
                    <td colspan="2">
                        <asp:CustomValidator ID="CV_Enddate" runat="server" 
                            onservervalidate="CV_Enddate_ServerValidate1" Display="Dynamic"></asp:CustomValidator>
                    </td>
                </tr>
                <tr>
                    <td align="right">
                    </td>
                    <td align="left" colspan="2">
                        <asp:LinkButton ID="lbtn_Add" runat="server" BorderStyle="None" 
                            CssClass="lnkSubmit" onclick="lbtn_Add_Click">Add</asp:LinkButton>
                        &nbsp;&nbsp;<asp:LinkButton ID="lbtn_Update" runat="server" BorderStyle="None" 
                            CssClass="lnkSubmit" onclick="lbtn_Update_Click">Update</asp:LinkButton>
                        &nbsp;&nbsp;<asp:LinkButton ID="lbtn_Cancel" runat="server" BorderStyle="None" 
                            CausesValidation="False" CssClass="lnkSubmit" onclick="lbtn_Cancel_Click">Cancel</asp:LinkButton>
                    </td>
                </tr>
                <tr>
                    <td>
                        </td>
                    <td colspan="2">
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
                <tr id="btnfalse" runat="server">
                    <td align="left">&nbsp;
                        <asp:LinkButton ID="lbtn_NewAMC" runat="server" BorderStyle="None" 
                            CausesValidation="False" CssClass="New-Button" Height="20px" 
                            Width="110px" onclick="lbtn_NewAMC_Click">&nbsp;&nbsp;New AMC Group</asp:LinkButton>
                        &nbsp;&nbsp;
                        <asp:LinkButton ID="lbtn_DeleteAMC" runat="server" CssClass="New-Button" 
                            Height="20px" onclick="lbtn_DeleteAMC_Click" Width="90px" 
                            CausesValidation="False">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Delete</asp:LinkButton>
                    </td>
                </tr>
                <tr>
                    <td height="20px" align="center" bgcolor="#719DDB"><strong>AMC Details</strong></td>
                </tr>
                <tr>
                    <td height="5px">
                        </td>
                </tr>
                <tr>
                    <td>
                    <asp:GridView ID="gv_AMC" runat="server" 
                        AllowSorting="True" AutoGenerateColumns="False" CellPadding="4" 
                        CssClass="Grid_Text" PageSize="25" 
                        Width="98%" DataKeyNames="AMCID" AllowPaging="True" 
                            onpageindexchanging="gv_AMC_PageIndexChanging" 
                            onrowcreated="gv_AMC_RowCreated" onrowdatabound="gv_AMC_RowDataBound" 
                            onrowdeleting="gv_AMC_RowDeleting" 
                            onselectedindexchanged="gv_AMC_SelectedIndexChanged" 
                            onsorting="gv_AMC_Sorting">
                        <RowStyle Height="20px" 
                            HorizontalAlign="Left" />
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
                            <asp:BoundField HeaderText="AMCID" DataField="AMCID"></asp:BoundField>
                            <asp:BoundField DataField="AMC_Code" HeaderText="AMC Code" 
                                InsertVisible="False" ReadOnly="True" SortExpression="AMC_Code" />
                            <asp:BoundField DataField="AMC_From" HeaderText="AMC From" 
                                SortExpression="AMC_From" />
                            <asp:BoundField DataField="AMC_To" HeaderText="AMC To" 
                                SortExpression="AMC_To" />
                            <asp:BoundField DataField="VendID" HeaderText="VendID" />
                            <asp:BoundField DataField="VendName" HeaderText="VendName" />
                            <asp:BoundField DataField="SAID" HeaderText="SAID" />
                            <asp:ButtonField CommandName="Select" Text="Edit" />
                            <asp:ButtonField CommandName="Delete" Text="Delete" >
                                <ItemStyle Width="40px" />
                            </asp:ButtonField>
                            <asp:TemplateField>
                            <ItemTemplate>
                                <asp:LinkButton ID="lnk_history" runat="server" ForeColor="#08088A" 
                                    onclick="lnk_history_Click">History</asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        </Columns>
                        <PagerStyle Font-Bold="True" 
                            HorizontalAlign="Center" />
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

