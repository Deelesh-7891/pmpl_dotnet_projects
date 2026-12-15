<%@ Page Language="C#" MasterPageFile= "~/Admin/Masters/AdminMaster.master" AutoEventWireup="true" CodeFile="DepartmentMaster.aspx.cs" Inherits="Admin_Masters_DepartmentMaster" Title="Admin: Department Master" %>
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
                <legend id="ld" runat="server" class="Literal-text">Add/Update Department</legend>
            <table style="width:100%;" class="text-font" bgcolor="#E8E8E8">
                <tr>
                    <td align="right" height="10px">
                        </td>
                    <td>
                        </td>
                </tr>
                <tr>
                    <td align="right" width="40%">
                        Department Name:</td>
                    <td>
                        <asp:TextBox ID="txt_DeptName" runat="server" MaxLength="50"></asp:TextBox>
                        &nbsp;<asp:RequiredFieldValidator ID="rfv_DeptName" runat="server" 
                            ControlToValidate="txt_DeptName" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator></td>
                </tr>
                <tr>
                    <td align="right">
                        Department Description:</td>
                    <td>
                        <asp:TextBox ID="txt_DeptDesc" runat="server" MaxLength="100"></asp:TextBox>
                        &nbsp;</td>
                </tr>
                <tr>
                    <td align="right" height="10px">
                        &nbsp;</td>
                    <td>
                        &nbsp;</td>
                </tr>
                <tr>
                    <td align="right">
                    </td>
                    <td align="left">
                        <asp:LinkButton ID="lbtn_add" runat="server" BorderStyle="None" 
                            CssClass="lnkSubmit" onclick="lbtn_add_Click">Add</asp:LinkButton>
                        &nbsp;
                        <asp:LinkButton ID="lbtn_update" runat="server" BorderStyle="None" 
                            CssClass="lnkSubmit" onclick="lbtn_update_Click">Update</asp:LinkButton>
                        &nbsp; <asp:LinkButton ID="lbtn_cancel" runat="server" BorderStyle="None" 
                            CausesValidation="False" CssClass="lnkSubmit" onclick="lbtn_cancel_Click">Cancel</asp:LinkButton>
                    </td>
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
                    <td align="left">&nbsp;<asp:LinkButton ID="lbtn_Department" runat="server" CausesValidation="False" 
                            CssClass="New-Button" Height="20px" onclick="lbtn_Department_Click" 
                            Width="110px">&nbsp;&nbsp;New Department</asp:LinkButton>&nbsp;&nbsp;
                        <asp:LinkButton ID="lbtn_DeleteDept" runat="server" CssClass="New-Button" 
                            Height="20px" onclick="lbtn_DeleteDept_Click" Width="80px">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Delete</asp:LinkButton>
                    </td>
                </tr>
                <tr>
                    <td height="20px" align="center" bgcolor="#CCCCFF"><strong>Department Details</strong></td>
                </tr>
                <tr>
                    <td height="5px">
                        </td>
                </tr>
                <tr>
                    <td>
                    <asp:GridView ID="gv_Department" runat="server" 
                        AllowSorting="True" AutoGenerateColumns="False" CellPadding="4" 
                        PageSize="25" 
                        Width="99%" DataKeyNames="DeptID" 
                            onrowcreated="gv_Department_RowCreated" 
                            onrowdatabound="gv_Department_RowDataBound" 
                            onselectedindexchanged="gv_Department_SelectedIndexChanged" 
                            onsorting="gv_Department_Sorting" 
                            onrowdeleting="gv_Department_RowDeleting" AllowPaging="True" 
                            onpageindexchanging="gv_Department_PageIndexChanging">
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
                            <asp:BoundField HeaderText="DeptID" DataField="DeptID"></asp:BoundField>
                            <asp:BoundField HeaderText="Dept Name " 
                                InsertVisible="False" ReadOnly="True" DataField="DeptName" 
                                SortExpression="DeptName" />
                            <asp:BoundField HeaderText="Dept Desription" DataField="DeptDesc" 
                                SortExpression="DeptDesc" />
                            <asp:BoundField HeaderText="Status" DataField="Status" />
                            <asp:ButtonField CommandName="Select" Text="Edit" />
                            <asp:ButtonField CommandName="Delete" Text="Delete" >
                                <ItemStyle Width="40px" />
                            </asp:ButtonField>
                            <asp:ButtonField CommandName="Delete" Text="Put In" />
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
<%--<asp:Content ID="Content3" ContentPlaceHolderID="cphAdminLeft" Runat="Server">

    <my:uc ID="uc1" runat="server" />

</asp:Content>--%>