<%@ Page Language="C#" MasterPageFile="~/Admin/Masters/AdminMaster.master" AutoEventWireup="true" CodeFile="Category.aspx.cs" Inherits="Admin_Masters_Category" Title="Admin: Category Master" %>
<%--<%@ Register Src="~/Admin/UserControls/ucAdmin.ascx" TagPrefix="my" TagName="uc" %>--%>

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
                <legend id="ld" runat="server" class="Literal-text">Add Category</legend>
            <table style="width:100%;" class="text-font" bgcolor="#E8E8E8">
                <tr>
                    <td align="right" height="10px">
                        </td>
                    <td>
                        </td>
                </tr>
                <tr>
                    <td align="right" width="40%">
                        Category:</td>
                    <td>
                        <asp:TextBox ID="txt_Category" runat="server" MaxLength="50" Width="200px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_Category" runat="server" 
                            ControlToValidate="txt_Category" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                                            </td>
                </tr>
                <tr>
                    <td align="right">
                        Description:</td>
                    <td>
                        <asp:TextBox ID="txt_Desc" runat="server" MaxLength="100" Width="300px"></asp:TextBox>
                        </td>
                </tr>
                <tr>
                    <td align="right" height="10px">
                        &nbsp;</td>
                    <td>
                        &nbsp;</td>
                </tr>
                <tr id="btnfalse" runat="server">
                    <td align="right">
                    </td>
                    <td align="left">
                        <asp:LinkButton ID="lbtn_Add" runat="server" BorderStyle="None" 
                            CssClass="lnkSubmit" onclick="lbtn_Add_Click" CausesValidation="false">Add</asp:LinkButton>
                        &nbsp;&nbsp;<asp:LinkButton ID="lbtn_Update" runat="server" BorderStyle="None" 
                            CssClass="lnkSubmit" onclick="lbtn_Update_Click">Update</asp:LinkButton>
                        &nbsp;&nbsp;<asp:LinkButton ID="lbtn_Cancel" runat="server" BorderStyle="None" 
                            CausesValidation="False" CssClass="lnkSubmit" onclick="lbtn_Cancel_Click">Cancel</asp:LinkButton>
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
                    <td align="left">&nbsp;
                        <asp:LinkButton ID="lbtn_NewCat" runat="server" BorderStyle="None" 
                            CausesValidation="False" CssClass="New-Button" Height="20px" 
                            Width="90px" onclick="lbtn_NewCat_Click">&nbsp;&nbsp;New Category</asp:LinkButton>
                        &nbsp;&nbsp;
                        <asp:LinkButton ID="lbtn_DeleteCat" runat="server" CssClass="New-Button" 
                            Height="20px" onclick="lbtn_DeleteCat_Click" Width="80px">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Delete</asp:LinkButton>
                    </td>
                </tr>
                <tr>
                    <td height="20px" align="center" bgcolor="#719DDB"><strong>Category Details</strong></td>
                </tr>
                <tr>
                    <td height="5px">
                        </td>
                </tr>
                <tr>
                    <td>
                    <asp:GridView ID="gv_Category" runat="server" 
                        AllowSorting="True" AutoGenerateColumns="False" CellPadding="4" 
                        CssClass="Grid_Text" PageSize="25" 
                        Width="98%" DataKeyNames="CatID" AllowPaging="True" 
                            onpageindexchanging="gv_Category_PageIndexChanging" 
                            onrowcreated="gv_Category_RowCreated" onrowdatabound="gv_Category_RowDataBound" 
                            onrowdeleting="gv_Category_RowDeleting" 
                            onselectedindexchanged="gv_Category_SelectedIndexChanged" 
                            onsorting="gv_Category_Sorting">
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
                            <asp:BoundField HeaderText="CatID" DataField="CatID"></asp:BoundField>
                            <asp:BoundField DataField="CatName" HeaderText="Category" 
                                InsertVisible="False" ReadOnly="True" SortExpression="CatName" />
                            <asp:BoundField DataField="CatDesc" HeaderText="Description" 
                                SortExpression="CatDesc" />
                            <asp:ButtonField CommandName="Select" Text="Edit" />
                            <asp:ButtonField CommandName="Delete" Text="Delete" >
                                <ItemStyle Width="40px" />
                            </asp:ButtonField>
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