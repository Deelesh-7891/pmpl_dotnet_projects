<%@ Page Language="C#" MasterPageFile= "~/Admin/Masters/AdminMaster.master" AutoEventWireup="true" CodeFile="DesignationMaster.aspx.cs" Inherits="Admin_Masters_DesignationMaster" Title="Admin: Designation Master" %>
<%--<%@ Register Src="~/Admin/UserControls/ucAdmin.ascx" TagPrefix="my" TagName="uc" %>
--%>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphAdmin" Runat="Server">
<asp:UpdatePanel ID="UpdatePanel1" runat="server">
    <ContentTemplate>
        <div>
            <fieldset id="fldSetAddUpdate" runat="server">
                <legend id="ld" runat="server" class="Literal-text">Add/Update Designation</legend>
            <table style="width:100%;" class="text-font" bgcolor="#E8E8E8">
                <tr>
                    <td align="right" height="10px">
                        </td>
                    <td>
                        </td>
                </tr>
                <tr>
                    <td align="right" width="40%">
                        Designation:</td>
                    <td>
                        <asp:TextBox ID="txt_Designation" runat="server" Width="300px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_Designation" runat="server" 
                            ControlToValidate="txt_Designation" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                                            </td>
                </tr>
                <tr>
                    <td align="right" height="10px">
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
                            onclick="lbtn_update_Click" BorderStyle="None" CssClass="lnkSubmit">Update</asp:LinkButton>
                        &nbsp;&nbsp;<asp:LinkButton ID="lbtn_Cancel" runat="server" CausesValidation="False" 
                            onclick="lbtn_Cancel_Click" BorderStyle="None" CssClass="lnkSubmit">Cancel</asp:LinkButton>
                    &nbsp;</td>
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
                        &nbsp;
                        <asp:LinkButton ID="lbtn_NewDesignation" runat="server" 
                            CausesValidation="False" CssClass="New-Button" Height="20px" 
                            onclick="lbtn_NewDesignation_Click" Width="110px">&nbsp;&nbsp;New Designation</asp:LinkButton>
                        &nbsp;&nbsp;&nbsp;
                        <asp:LinkButton ID="lbtn_DeleteDesig" runat="server" CssClass="New-Button" 
                            Height="20px" onclick="lbtn_DeleteDesig_Click" Width="80px">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Delete</asp:LinkButton>
                    </td>
                </tr>
                <tr>
                    <td height="20px" align="center" bgcolor="#CCCCFF"><strong>Designation Details</strong></td>
                </tr>
                <tr>
                    <td align="left" height="5px">
                        </td>
                </tr>
                <tr>
                    <td>
                    <asp:GridView ID="gv_Designation" runat="server" 
                        AllowSorting="True" AutoGenerateColumns="False" CellPadding="4" PageSize="25" 
                        Width="99%" DataKeyNames="DesigID" 
                        onrowdatabound="gv_Designation_RowDataBound" 
                        onrowcreated="gv_Designation_RowCreated" onsorting="gv_Designation_Sorting" 
                            onrowdeleting="gv_Designation_RowDeleting" 
                            onselectedindexchanged="gv_Designation_SelectedIndexChanged" 
                            AllowPaging="True" onpageindexchanging="gv_Designation_PageIndexChanging">
                        <RowStyle 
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
                            <asp:BoundField HeaderText="DesigID" DataField="DesigID"></asp:BoundField>
                            <asp:BoundField DataField="DesigName" HeaderText="Designation" 
                                InsertVisible="False" ReadOnly="True" SortExpression="DesigName" />
                            <asp:BoundField DataField="Status" HeaderText="Status" />
                            <asp:ButtonField CommandName="Select" Text="Edit" />
                            <asp:ButtonField CommandName="Delete" Text="Delete" >
                                <ItemStyle Width="40px" />
                            </asp:ButtonField>
                            <asp:ButtonField CommandName="Delete" Text="Put In" />
                        </Columns>
                        <PagerStyle Font-Bold="True" 
                            HorizontalAlign="Center" />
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