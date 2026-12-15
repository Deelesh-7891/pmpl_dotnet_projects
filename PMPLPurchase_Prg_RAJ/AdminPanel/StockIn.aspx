<%@ Page Language="C#" MasterPageFile= "~/AdminPanel/MasterPage.master" AutoEventWireup="true" CodeFile="StockIn.aspx.cs" Inherits="Admin_Masters_ItemMaster" Title="Admin: Stock Master" %>
<%--<%@ Register Src="~/Admin/UserControls/ucAssetMenu.ascx" TagPrefix="my" TagName="uc" %>
--%>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
   <link rel="stylesheet" href="http://code.jquery.com/ui/1.9.2/themes/base/jquery-ui.css" />
    <script src="http://code.jquery.com/jquery-1.8.3.js"></script>
    <script src="http://code.jquery.com/ui/1.9.2/jquery-ui.js"></script>
    <%--<script type="text/javascript">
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
</script>--%>
  <script type="text/javascript">
     $(function () {
         $("#<%=txt_BillDate.ClientID %>").datepicker();
     });
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
    <ContentTemplate>
        
        
    </ContentTemplate>
</asp:UpdatePanel>

    <div>
            <fieldset id="fldSetAddUpdate" runat="server">
            <div style=" background-color:#D9EAED; border-radius:2px;">
                </div>
                <legend id="ld" runat="server" class="Literal-text">Stock In/Update.</legend>
            </fieldset></div>
        <table bgcolor="#E8E8E8" class="text-font" style="width:100%;">
            <tr>
                <td align="right" height="10px"></td>
                <td></td>
            </tr>
            <tr>
                <td align="right" style="font-size:15px;" width="40%">Location Name:</td>
                <td>
                    <asp:DropDownList ID="ddl_Location" runat="server" CssClass="Dropdown" Height="40px" Width="257px">
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="rfv_ddl_Location" runat="server" ControlToValidate="ddl_Location" Display="Dynamic" ErrorMessage="*" InitialValue="0"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td>&nbsp; </td>
            </tr>
            <tr>
                <td align="right" style="font-size:15px;">Product Category:</td>
                <td>
                    <asp:DropDownList ID="ddl_ProductCategory" runat="server" CssClass="Dropdown" Height="40px" OnSelectedIndexChanged="ddl_ProductCategory_SelectedIndexChanged" AutoPostBack="true" Width="250px">
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddl_ProductCategory" Display="Dynamic" ErrorMessage="*" InitialValue="0"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td>&nbsp; </td>
            </tr>
            <tr>
                <td align="right" style="font-size:15px;">Product Code:</td>
                <td>
                    <asp:DropDownList ID="ddl_ProductCode" runat="server" CssClass="Dropdown" Height="40px" Width="500px">
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="rfv_ddl_ProductCode" runat="server" ControlToValidate="ddl_ProductCode" Display="Dynamic" ErrorMessage="*" InitialValue="0"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td>&nbsp; </td>
            </tr>
            <tr>
                <td align="right" style="font-size:15px;">QTY:</td>
                <td>
                    <asp:TextBox ID="txt_qty" runat="server" CssClass="button" Height="20px" Width="157px"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfv_qty" runat="server" ControlToValidate="txt_qty" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td align="right" height="10px" style="font-size:15px;">Bill Date:</td>
                <td>
                    <asp:TextBox ID="txt_BillDate" runat="server" CssClass="button" Height="20px" Width="157px" ></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfv_BillDate" runat="server" ControlToValidate="txt_BillDate" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td>&nbsp; </td>
            </tr>
            <tr>
                <td align="right" style="font-size:15px;">Bill No:</td>
                <td>
                    <asp:TextBox ID="txt_BillNo" runat="server" CssClass="button" Height="20px" Width="157px"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfv_BillNo" runat="server" ControlToValidate="txt_BillNo" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td>&nbsp; </td>
            </tr>
            <tr>
                <td align="right" style="font-size:15px;">Price:</td>
                <td>
                    <asp:TextBox ID="txt_Price" runat="server" CssClass="button" Height="20px" Width="157px"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfv_Price" runat="server" ControlToValidate="txt_Price" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td>&nbsp; </td>
            </tr>
            <tr>
                <td align="right" style="font-size:15px;">GST (%):</td>
                <td>
                    <asp:TextBox ID="txt_vat" runat="server" CssClass="button" Height="20px" Width="157px"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfv_vat" runat="server" ControlToValidate="txt_vat" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td>&nbsp; </td>
            </tr>
            <tr>
                <td align="right" style="font-size:15px;" width="40%">Vendor:</td>
                <td>
                    <asp:DropDownList ID="ddl_Vendor" runat="server" CssClass="Dropdown" Height="40px" Width="157px">
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="rfv_Vendor" runat="server" ControlToValidate="ddl_Vendor" Display="Dynamic" ErrorMessage="*" InitialValue="0"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td>&nbsp; </td>
            </tr>
            <tr>
                <td>&nbsp; </td>
            </tr>
            <tr>
                <td>&nbsp; </td>
                <td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:LinkButton ID="lbtn_add" runat="server" BorderStyle="None" CssClass="w3-button" onclick="lbtn_add_Click">Save</asp:LinkButton>
                    &nbsp;&nbsp;<asp:LinkButton ID="lbtn_update" runat="server" BorderStyle="None" CssClass="w3-button" onclick="lbtn_update_Click">Update</asp:LinkButton>
                    &nbsp;&nbsp;
                    <asp:LinkButton ID="lbtn_cancel" runat="server" BorderStyle="None" CausesValidation="False" CssClass="w3-button" onclick="lbtn_cancel_Click">Cancel</asp:LinkButton>
                </td>
            </tr>
        </table>
        </fieldset>
        <table class="text-font" style="width:100%;">
            <tr>
                <td align="center" height="20px">
                    <asp:Label ID="lbl_Msg" runat="server" SkinID="RedLableSkin"></asp:Label>
                </td>
            </tr>
            <%--    <tr>
                    <td align="left">&nbsp;
                        <asp:LinkButton ID="lbtn_Item" runat="server" BorderStyle="None" 
                            CausesValidation="False" CssClass="w3-button"
                            onclick="lbtn_Item_Click">NewProduct.</asp:LinkButton>
                        &nbsp;&nbsp;
                        <asp:LinkButton ID="lbtn_DeleteItm" runat="server" CssClass="w3-button "
                          onclick="lbtn_DeleteItm_Click" 
                            CausesValidation="False">Delete</asp:LinkButton>
                    </td>
                </tr>--%>
            <tr>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td style="text-align:center; height:20px; border:hidden; background-color:#DD0000; color:#FFFFFF; font-size:20px;"><strong>Stock IN Transaction Details</strong></td>
            </tr>
            <tr>
                <td height="5px"></td>
            </tr>
            <tr>
                <td>
                    <asp:GridView ID="gv_Item" runat="server" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" CellPadding="4" CssClass="Grid_Text" DataKeyNames="ItemCode" onpageindexchanging="gv_Item_PageIndexChanging" onrowcreated="gv_Item_RowCreated" onrowdatabound="gv_Item_RowDataBound" onrowdeleting="gv_Item_RowDeleting" onselectedindexchanged="gv_Item_SelectedIndexChanged" onsorting="gv_Item_Sorting" PageSize="15" Width="100%">
                        <RowStyle Height="20px" HorizontalAlign="Left" />
                        <AlternatingRowStyle BackColor="#C4C4C4" Font-Bold="true" ForeColor="White" />
                        <Columns>
                            <%--<asp:BoundField HeaderText="Item Code" DataField="ItemCode" 
                                SortExpression="ItemCode"></asp:BoundField>--%>
                            <asp:TemplateField HeaderStyle-BackColor="#005AAA" HeaderStyle-ForeColor="white" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <HeaderTemplate>
                                    <asp:CheckBox ID="chk" runat="server" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chk" runat="server" />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <%--<asp:TemplateField HeaderStyle-BackColor="#005AAA" HeaderStyle-ForeColor="white" HeaderText="Item Code" SortExpression="ItemCode">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnk_ItemCode" runat="server" ForeColor="#08088A" onclick="lnk_ItemCode_Click" Text='<%# Eval("ItemCode") %>'></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>--%>
                            <asp:BoundField DataField="ItemName" HeaderStyle-BackColor="#005AAA" HeaderStyle-ForeColor="white" HeaderText="Item Name" InsertVisible="False" ReadOnly="True" SortExpression="ItemName" />
                            <asp:BoundField DataField="ItemGroup" HeaderText="ItemGroupID" />
                            <asp:BoundField DataField="ItemGrpName" HeaderStyle-BackColor="#005AAA" HeaderStyle-ForeColor="white" HeaderText="Item Group" SortExpression="ItemGrpName" />
                            <asp:BoundField DataField="ItemNo" HeaderStyle-BackColor="#005AAA" HeaderStyle-ForeColor="white" HeaderText="Item No" />
                            <asp:TemplateField HeaderStyle-BackColor="#005AAA" HeaderStyle-ForeColor="white" HeaderText="Manage By">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chk_ManageBy" runat="server" Checked='<%# Bind("ManageBy") %>' Enabled="false" />
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <asp:CheckBox ID="CheckBox1" runat="server" Checked='<%# Bind("ManageBy") %>' />
                                </EditItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="Status" HeaderText="Status" />
                            <asp:ButtonField CommandName="Select" Text="Edit" />
                            <asp:ButtonField CommandName="Delete" Text="Delete">
                            <ItemStyle Width="40px" />
                            </asp:ButtonField>
                            <asp:ButtonField CommandName="Delete" Text="Put In" />
                        </Columns>
                        <PagerStyle BackColor="#005AAA" ForeColor="White" HorizontalAlign="Center" />
                        <PagerStyle Font-Bold="True" HorizontalAlign="Center" />
                        <HeaderStyle HorizontalAlign="Left" />
                        <AlternatingRowStyle Height="20px" />
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td>&nbsp;</td>
            </tr>
        </table>
        
    
</asp:Content>
<%--<asp:Content ID="Content3" ContentPlaceHolderID="cphAdminLeft" Runat="Server">

    <my:uc ID="uc1" runat="server" />

</asp:Content>--%>