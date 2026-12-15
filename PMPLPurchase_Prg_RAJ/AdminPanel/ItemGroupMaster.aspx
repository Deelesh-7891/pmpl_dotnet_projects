<%@ Page Language="C#" MasterPageFile= "~/AdminPanel/MasterPage.master" AutoEventWireup="true" CodeFile="ItemGroupMaster.aspx.cs" Inherits="Admin_Masters_ItemGroupMaster" Title="Admin: Item Group Master" %>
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
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<asp:UpdatePanel ID="UpdatePanel1" runat="server">
    <ContentTemplate>
        <div>
            <fieldset id="fldSetAddUpdate" runat="server">
            <legend id="ld" runat="server" class="Literal-text">Product Category Information.</legend>
            <table style="width:100%;" class="text-font">
                <tr>
                    <td align="right">
                        </td>
                    <td>
                        </td>
                </tr>
                <tr>
                    <td align="right" width="40%" style="font-size:15PX;">
                        Category Code:</td>
                    <td>
                        <asp:TextBox ID="txt_IgCode" runat="server" MaxLength="15" CssClass="button"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_IgCode" runat="server" 
                            ControlToValidate="txt_IgCode" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                                            </td>
                </tr>
                <tr>
                    <td>&nbsp;</td>
                </tr>
                <tr>
                    <td align="right" style="font-size:15PX;">
                        Category Name:</td>
                    <td>
                        <asp:TextBox ID="txt_IgName" runat="server" MaxLength="50" CssClass="button"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_IgName" runat="server" 
                            ControlToValidate="txt_IgName" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </td>
                    
                </tr>
                <tr>
                <td>
                &nbsp;
                </td>
                </tr>
                <tr>
                <td align="right" style="font-size:15px;">
                Description:
                </td>
                <td>
                <asp:TextBox ID="txt_Description" runat="server" Width="300px" Height="150px" CssClass="button"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfv_Description" runat="server" 
                            ControlToValidate="txt_Description" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                </td>
                </tr>
               
                <tr>
                    <td align="right">
                    </td>
                    <td></td>
                    <td>
                       <asp:LinkButton ID="lbtn_add" runat="server" BorderStyle="None" 
                            CssClass="w3-button" onclick="lbtn_add_Click">  Save</asp:LinkButton>
                        &nbsp;&nbsp;<asp:LinkButton ID="lbtn_update" runat="server" BorderStyle="None" 
                             CssClass="w3-button" onclick="lbtn_update_Click">Update</asp:LinkButton>&nbsp;
                        <asp:LinkButton ID="lbtn_cancel" runat="server" BorderStyle="None" 
                            CausesValidation="False" CssClass="w3-button" onclick="lbtn_cancel_Click">Cancel</asp:LinkButton>
                        &nbsp;&nbsp;
                    </td>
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
                        <asp:LinkButton ID="lbtn_ItemGroup" Width="150px" runat="server" CausesValidation="False" 
                             CssClass="w3-button" OnClick="lbtn_ItemGroup_Click" 
                            >New
                        Category</asp:LinkButton>
                        &nbsp;
                        <asp:LinkButton ID="lbtn_DeleteItmGrp" runat="server" CssClass="w3-button" 
                            onclick="lbtn_DeleteItmGrp_Click" Width="100px">Delete</asp:LinkButton>
                    </td>
                   </tr>
                <tr>
                    <td>
                        &nbsp;
                    </td>
                </tr>
                <tr>
                    <td style="text-align:center; height:20px; border:hidden; background-color:#DD0000; color:#FFFFFF; font-size:15px;"><strong>Product Category Details.</strong></td>
                </tr>
                <tr>
                    <td height="5px">
                        </td>
                </tr>
                <tr>
                    <td>
                    <asp:GridView ID="gv_ItemGroup" runat="server" 
                        AllowSorting="True" AutoGenerateColumns="False" CellPadding="4" 
                        CssClass="Grid_Text" PageSize="15" 
                        Width="100%" DataKeyNames="CategoryCode" onrowcreated="gv_ItemGroup_RowCreated" 
                            onrowdatabound="gv_ItemGroup_RowDataBound" 
                            onrowdeleting="gv_ItemGroup_RowDeleting" 
                            onselectedindexchanged="gv_ItemGroup_SelectedIndexChanged" 
                            onsorting="gv_ItemGroup_Sorting" AllowPaging="True"
                            onpageindexchanging="gv_ItemGroup_PageIndexChanging">
                        <RowStyle HorizontalAlign="center" />
                        <AlternatingRowStyle BackColor="#C4C4C4" ForeColor="White" Font-Bold="true"/>
                        <Columns>
                             <asp:TemplateField HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-ForeColor="White" HeaderStyle-BackColor="#005AAA">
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
                                <asp:TemplateField HeaderText="CategoryCode" HeaderStyle-ForeColor="white" HeaderStyle-BackColor="#005AAA" SortExpression="CategoryCode ">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnk_ItemGrCode" runat="server" ForeColor="#08088A"  
                                                Text='<%# Eval("CategoryCode") %>' onclick="lnk_ItemGrCode_Click" 
                                                CausesValidation="False"></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                            <asp:BoundField DataField="CategoryName" HeaderText="CategoryName" HeaderStyle-ForeColor="White" HeaderStyle-BackColor="#005AAA" 
                                InsertVisible="False" ReadOnly="True" SortExpression="CategoryName" />
                            <asp:BoundField DataField="Status" HeaderText="Status" />
                            <asp:ButtonField CommandName="Select" Text="Edit" />
                            <asp:ButtonField CommandName="Delete" Text="Delete" >
                                <ItemStyle Width="40px" />
                            </asp:ButtonField>
                            <asp:ButtonField CommandName="Delete" Text="Put In" />
                        </Columns>
                        <PagerStyle BackColor="#005AAA" ForeColor="White" HorizontalAlign="Center" />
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