<%@ Page Language="C#" MasterPageFile= "~/Admin/Masters/AdminMaster.master" AutoEventWireup="true" CodeFile="ItemGroupMaster.aspx.cs" Inherits="Admin_Masters_ItemGroupMaster" Title="Admin: Item Group Master" %>
<%--<%@ Register Src="~/Admin/UserControls/ucAssetMenu.ascx" TagPrefix="my" TagName="uc" %>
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
                <legend id="ld" runat="server" class="Literal-text">Add/Update Item Group</legend>
            <table style="width:100%;" class="text-font">
                <tr>
                    <td align="right">
                        </td>
                    <td>
                        </td>
                </tr>
                <tr>
                    <td align="right" width="40%">
                        ItemGroup Code:</td>
                    <td>
                        <asp:TextBox ID="txt_IgCode" runat="server" MaxLength="20"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_IgCode" runat="server" 
                            ControlToValidate="txt_IgCode" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                                            </td>
                </tr>
                <tr>
                    <td align="right">
                        ItemGroup Name:</td>
                    <td>
                        <asp:TextBox ID="txt_IgName" runat="server" MaxLength="50"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_IgName" runat="server" 
                            ControlToValidate="txt_IgName" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </td>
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
                    <td>
                        <asp:LinkButton ID="lbtn_add" runat="server" BorderStyle="None" 
                            CssClass="lnkSubmit" onclick="lbtn_add_Click">Add</asp:LinkButton>
                        &nbsp;&nbsp;<asp:LinkButton ID="lbtn_update" runat="server" BorderStyle="None" 
                            CssClass="lnkSubmit" onclick="lbtn_update_Click">Update</asp:LinkButton>&nbsp;
                        <asp:LinkButton ID="lbtn_cancel" runat="server" BorderStyle="None" 
                            CausesValidation="False" CssClass="lnkSubmit" onclick="lbtn_cancel_Click">Cancel</asp:LinkButton>
                        &nbsp;&nbsp;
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
                        <asp:LinkButton ID="lbtn_ItemGroup" runat="server" CausesValidation="False" 
                            CssClass="New-Button" Height="20px" onclick="lbtn_ItemGroup_Click" 
                            Width="100px">&nbsp;New Item 
                        Group</asp:LinkButton>
                        &nbsp;&nbsp;&nbsp;
                        <asp:LinkButton ID="lbtn_DeleteItmGrp" runat="server" CssClass="New-Button" 
                            Height="20px" onclick="lbtn_DeleteItmGrp_Click" Width="80px">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Delete</asp:LinkButton>
                    </td>
                </tr>
                <tr>
                    <td height="20px" align="center" bgcolor="#CCCCFF"><strong>Item Group Details</strong></td>
                </tr>
                <tr>
                    <td height="5px">
                        </td>
                </tr>
                <tr>
                    <td>
                    <asp:GridView ID="gv_ItemGroup" runat="server" 
                        AllowSorting="True" AutoGenerateColumns="False" CellPadding="4" 
                        CssClass="Grid_Text" PageSize="25" 
                        Width="99%" DataKeyNames="ItemGrpCode" onrowcreated="gv_ItemGroup_RowCreated" 
                            onrowdatabound="gv_ItemGroup_RowDataBound" 
                            onrowdeleting="gv_ItemGroup_RowDeleting" 
                            onselectedindexchanged="gv_ItemGroup_SelectedIndexChanged" 
                            onsorting="gv_ItemGroup_Sorting" AllowPaging="True" 
                            onpageindexchanging="gv_ItemGroup_PageIndexChanging">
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
                            <%--<asp:BoundField HeaderText="ItemGroup Code" DataField="ItemGrpCode" 
                                SortExpression="ItemGrpCode"></asp:BoundField>--%>
                                <asp:TemplateField HeaderText="ItemGroup Code" SortExpression="ItemGrpCode">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnk_ItemGrCode" runat="server" ForeColor="#08088A" 
                                                Text='<%# Eval("ItemGrpCode") %>' onclick="lnk_ItemGrCode_Click" 
                                                CausesValidation="False"></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                            <asp:BoundField DataField="ItemGrpName" HeaderText="ItemGroup Name" 
                                InsertVisible="False" ReadOnly="True" SortExpression="ItemGrpName" />
                            <asp:BoundField DataField="Status" HeaderText="Status" />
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