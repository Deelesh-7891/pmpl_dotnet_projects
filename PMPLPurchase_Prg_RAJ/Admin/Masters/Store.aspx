<%@ Page Language="C#" MasterPageFile= "~/Admin/Masters/AdminMaster.master" AutoEventWireup="true" CodeFile="Store.aspx.cs" Inherits="Admin_Masters_Store" Title="Admin: Store Master" %>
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
            var confirmed = window.confirm("Some Records may not be deleted due to in Use ?");
            return(confirmed);
        }
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphAdmin" Runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
    <ContentTemplate>
        <div>
            <fieldset id="fldSetAddUpdate" runat="server">
                <legend id="ld" runat="server" class="Literal-text">Add/Update Store</legend>
            <table style="width:100%;" class="text-font" bgcolor="#E8E8E8">
                <tr>
                    <td align="right" height="15px" width="40%">
                        </td>
                    <td>
                        </td>
                </tr>
                <tr>
                    <td align="right">
                        Store:</td>
                    <td>
                        <asp:TextBox ID="txt_Store" runat="server" MaxLength="25"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_Store" runat="server" 
                            ControlToValidate="txt_Store" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                                            </td>
                </tr>
                <tr>
                    <td align="right">
                        Location:</td>
                    <td>
                        <asp:DropDownList ID="ddl_Location" runat="server" Width="129px">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfv_Location" runat="server" 
                            ControlToValidate="ddl_Location" Display="Dynamic" ErrorMessage="*" 
                            InitialValue="0"></asp:RequiredFieldValidator>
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
                    <td align="left">
                        <asp:LinkButton ID="lbtn_add" runat="server" BorderStyle="None" 
                            CssClass="lnkSubmit" onclick="lbtn_add_Click">Add</asp:LinkButton>
                        &nbsp;&nbsp;<asp:LinkButton ID="lbtn_update" runat="server" BorderStyle="None" 
                            CssClass="lnkSubmit" onclick="lbtn_update_Click">Update</asp:LinkButton>&nbsp;&nbsp;<asp:LinkButton ID="lbtn_cancel" runat="server" BorderStyle="None" 
                            CausesValidation="False" CssClass="lnkSubmit" onclick="lbtn_cancel_Click">Cancel</asp:LinkButton></td>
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
                    <td align="left">&nbsp;<asp:LinkButton ID="lbtn_Store" runat="server" CausesValidation="False" 
                            CssClass="New-Button" Height="20px" onclick="lbtn_Store_Click" 
                            Width="80px">&nbsp;&nbsp;&nbsp;&nbsp;New Store</asp:LinkButton>&nbsp;&nbsp;&nbsp;
                        <asp:LinkButton ID="lbtn_DeleteStore" runat="server" CssClass="New-Button" 
                            Height="20px" onclick="lbtn_DeleteStore_Click" Width="80px">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Delete</asp:LinkButton>
                    </td>
                </tr>
                <tr>
                    <td height="20px" align="center" bgcolor="#CCCCFF"><strong>Store Details</strong></td>
                </tr>
                <tr>
                    <td height="5px" align="center">
                        <asp:Label ID="lbl_condition" runat="server" Font-Bold="True" 
                            ForeColor="Purple" 
                            Text="Gatewarehouse store need to be create on each location for PO/GRPO purposes"></asp:Label>
                        </td>
                </tr>
                <tr>
                    <td>
                    <asp:GridView ID="gv_Store" runat="server" 
                        AllowSorting="True" AutoGenerateColumns="False" CellPadding="4" 
                        PageSize="25" 
                        Width="99%" DataKeyNames="StoreID" 
                        onrowdatabound="gv_Store_RowDataBound" 
                        onrowcreated="gv_Store_RowCreated" onsorting="gv_Store_Sorting" 
                            onrowdeleting="gv_Store_RowDeleting" 
                            onselectedindexchanged="gv_Store_SelectedIndexChanged" AllowPaging="True" 
                            onpageindexchanging="gv_Store_PageIndexChanging1">
                        <FooterStyle BackColor="#5D7B9D" ForeColor="White" />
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
                            <asp:BoundField HeaderText="StoreID" DataField="StoreID"></asp:BoundField>
                            <asp:BoundField DataField="StoreName" HeaderText="Store" 
                                InsertVisible="False" ReadOnly="True" SortExpression="StoreName" />
                            <asp:BoundField DataField="LocID" HeaderText="LocID" />
                            <asp:BoundField DataField="LocName" HeaderText="Location" 
                                SortExpression="LocName" />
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