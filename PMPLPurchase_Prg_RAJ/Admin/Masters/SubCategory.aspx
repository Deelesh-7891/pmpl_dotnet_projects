<%@ Page Language="C#" MasterPageFile="~/Admin/Masters/AdminMaster.master" AutoEventWireup="true" CodeFile="SubCategory.aspx.cs" Inherits="Admin_Masters_SubCategory" Title="Admin: Sub Category Master" %>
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
                <legend class="Literal-text"><asp:Literal ID="ltl_Head" Text="Add SubCategory" runat="server"/></legend>
            <table style="width:100%;" class="text-font" bgcolor="#E8E8E8">
                <tr>
                    <td align="right" height="10px">
                        </td>
                    <td>
                        </td>
                </tr>
                <tr>
                    <td align="right" width="35%">
                        Category:</td>
                    <td>
                        <asp:DropDownList ID="ddl_Cat" runat="server" Width="129px">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfv_Category" runat="server" 
                            ControlToValidate="ddl_Cat" Display="Dynamic" ErrorMessage="*" InitialValue="0"></asp:RequiredFieldValidator>
                                            </td>
                </tr>
                <tr>
                    <td align="right" width="35%">
                        Sub Category:</td>
                    <td>
                        <asp:TextBox ID="txt_SubCategory" runat="server" MaxLength="50" Width="200px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_SubCat" runat="server" 
                            ControlToValidate="txt_SubCategory" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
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
                            CssClass="lnkSubmit" onclick="lbtn_Add_Click">Add</asp:LinkButton>
                        &nbsp;&nbsp;<asp:LinkButton ID="lbtn_Update" runat="server" BorderStyle="None" 
                            CssClass="lnkSubmit" onclick="lbtn_Update_Click">Update</asp:LinkButton>
                        &nbsp;&nbsp;<asp:LinkButton ID="lbtn_Cancel" runat="server" BorderStyle="None" 
                            CausesValidation="False" CssClass="lnkSubmit" onclick="lbtn_Cancel_Click">Cancel</asp:LinkButton>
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
                    <td align="left">&nbsp;<asp:LinkButton ID="lbtn_NewSubCat" runat="server" BorderStyle="None" 
                            CausesValidation="False" CssClass="New-Button" Height="20px" 
                            Width="120px" onclick="lbtn_NewSubCat_Click">&nbsp;&nbsp;&nbsp;New Sub Category</asp:LinkButton>
                        &nbsp;&nbsp;
                        <asp:LinkButton ID="lbtn_DeleteSubCat" runat="server" CssClass="New-Button" 
                            Height="20px" onclick="lbtn_DeleteSubCat_Click" Width="80px">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Delete</asp:LinkButton>
                    </td>
                </tr>
                <tr>
                    <td height="20px" align="center" bgcolor="#CCCCFF"><strong>Sub Category Details</strong></td>
                </tr>
                <tr>
                    <td height="5px">
                        </td>
                </tr>
                <tr>
                    <td>
                    <asp:GridView ID="gv_SubCategory" runat="server" 
                        AllowSorting="True" AutoGenerateColumns="False" CellPadding="4" 
                        CssClass="Grid_Text" PageSize="25" 
                        Width="99%" DataKeyNames="SubCatID" AllowPaging="True" 
                            onpageindexchanging="gv_SubCategory_PageIndexChanging" 
                            onrowcreated="gv_SubCategory_RowCreated" onrowdatabound="gv_SubCategory_RowDataBound" 
                            onrowdeleting="gv_SubCategory_RowDeleting" 
                            onselectedindexchanged="gv_SubCategory_SelectedIndexChanged" 
                            onsorting="gv_SubCategory_Sorting">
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
                            </asp:TemplateField>
                            <asp:BoundField DataField="SubCatID" HeaderText="SubCatID" />
                            <asp:BoundField DataField="Category" HeaderText="Category" 
                                InsertVisible="False" ReadOnly="True" SortExpression="Category" />
                            <asp:BoundField DataField="SubCatName" HeaderText="SubCategory" 
                                SortExpression="SubCatName" />
                            <asp:BoundField DataField="SubCatDesc" HeaderText="Description" 
                                SortExpression="SubCatDesc" />
                            <asp:BoundField HeaderText="CatID" DataField="CatID"></asp:BoundField>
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