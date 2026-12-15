<%@ Page Language="C#" MasterPageFile="~/Admin/Masters/AdminMaster.master" AutoEventWireup="true" CodeFile="RequestItem.aspx.cs" Inherits="Admin_Masters_RequestItem" Title="Admin: Request Item" %>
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
                <legend class="Literal-text"><asp:Literal ID="ltl_Head" Text="Add Request Item" runat="server"/></legend>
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
                        <asp:DropDownList ID="ddl_Category" runat="server" AutoPostBack="True" 
                            onselectedindexchanged="ddl_Category_SelectedIndexChanged">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfv_Category" runat="server" 
                            ControlToValidate="ddl_Category" ErrorMessage="*" Display="Dynamic" 
                            InitialValue="0"></asp:RequiredFieldValidator>
                                            </td>
                </tr>
                <tr>
                    <td align="right">
                        SubCategory:</td>
                    <td>
                        <asp:DropDownList ID="ddl_SubCategory" runat="server">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfv_SubCat" runat="server" 
                            ControlToValidate="ddl_SubCategory" ErrorMessage="*" Display="Dynamic" 
                            InitialValue="0"></asp:RequiredFieldValidator>
                        </td>
                </tr>
                <tr>
                    <td align="right">
                        Request Item:</td>
                    <td>
                        <asp:TextBox ID="txt_ReqItem" runat="server" MaxLength="50"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_ReqItm" runat="server" 
                            ControlToValidate="txt_ReqItem" ErrorMessage="*" Display="Dynamic"></asp:RequiredFieldValidator>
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
                            CssClass="lnkSubmit" onclick="lbtn_update_Click">Update</asp:LinkButton>
                        &nbsp;&nbsp;<asp:LinkButton ID="lbtn_cancel" runat="server" BorderStyle="None" 
                            CausesValidation="False" CssClass="lnkSubmit" onclick="lbtn_cancel_Click">Cancel</asp:LinkButton>
                        &nbsp;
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
                    <td align="left">&nbsp;<asp:LinkButton ID="lbtn_ReqItem" runat="server" BorderStyle="None" 
                            CausesValidation="False" CssClass="New-Button" Height="20px" 
                            onclick="lbtn_ReqItem_Click" Width="120px">&nbsp;&nbsp;&nbsp;New Request Item</asp:LinkButton>
                        &nbsp;&nbsp;&nbsp;
                        <asp:LinkButton ID="lbtn_DeleteItm" runat="server" CssClass="New-Button" 
                            Height="20px" onclick="lbtn_DeleteItm_Click" Width="80px">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Delete</asp:LinkButton>
                    </td>
                </tr>
                <tr>
                    <td height="20px" align="center" bgcolor="#CCCCFF"><strong>Request Item Details</strong></td>
                </tr>
                <tr>
                    <td height="5px">
                        </td>
                </tr>
                <tr>
                    <td>
                    <asp:GridView ID="gv_RequestItem" runat="server" 
                        AllowSorting="True" AutoGenerateColumns="False" CellPadding="4" PageSize="25" 
                        Width="99%" DataKeyNames="ReqItmID" AllowPaging="True" 
                            onrowcreated="gv_RequestItem_RowCreated" onrowdatabound="gv_RequestItem_RowDataBound" 
                            onrowdeleting="gv_RequestItem_RowDeleting" 
                            onselectedindexchanged="gv_RequestItem_SelectedIndexChanged" 
                            onsorting="gv_RequestItem_Sorting" 
                            onpageindexchanging="gv_RequestItem_PageIndexChanging">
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
                            <asp:BoundField HeaderText="ReqItmID" DataField="ReqItmID"></asp:BoundField>
                            <asp:BoundField DataField="Category" HeaderText="Category" 
                                SortExpression="Category" />
                            <asp:BoundField DataField="SubCatName" HeaderText="SubCategory" 
                                SortExpression="SubCatName" />
                            <asp:BoundField DataField="ReqItem" HeaderText="Item Name" 
                                InsertVisible="False" ReadOnly="True" SortExpression="ItemName" />
                            <asp:BoundField DataField="CatID" HeaderText="CatID" />
                            <asp:BoundField DataField="SubCatID" HeaderText="SubCatID" />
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