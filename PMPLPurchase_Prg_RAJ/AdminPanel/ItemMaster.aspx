<%@ Page Language="C#" MasterPageFile= "~/AdminPanel/MasterPage.master" AutoEventWireup="true" CodeFile="ItemMaster.aspx.cs" Inherits="Admin_Masters_ItemMaster" Title="Admin: Item Master" %>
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
                <legend id="ld" runat="server" class="Literal-text">Update Item Master</legend>
            <table style="width:100%;" class="text-font" bgcolor="#E8E8E8">
                <tr>
                    <td align="right" height="10px">
                        </td>
                    <td>
                        </td>
                </tr>
                <tr>
                    <td align="right" width="40%" style="font-size:15px;">
                        Stock Category:</td>
                    <td>
                    <asp:DropDownList ID="ddl_ItemGroup" runat="server" Width="157px" CssClass="Dropdown" Height="40px">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfv_ddl_ItemGroup" runat="server" 
                            ControlToValidate="ddl_ItemGroup" Display="Dynamic" ErrorMessage="*" 
                            InitialValue="0"></asp:RequiredFieldValidator>
                                            </td>
                </tr>
                <tr>
                    <td>
                        &nbsp;
                    </td>
                </tr>
                     <tr>
                    <td align="right" style="font-size:15px;">
                        Product Code:</td>
                    <td>
                     <asp:TextBox ID="txt_ProductCode" runat="server" Width="157px" Height="20px" CssClass="button"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_ItemCode" runat="server" 
                            ControlToValidate="txt_ProductCode" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                    </td>
                    </tr>
                               <tr>
                    <td>
                        &nbsp;
                    </td>
                </tr>
                 <tr>
                    <td align="right" style="font-size:15px;">
                        Product Name:</td>
                    <td>
                        <asp:TextBox ID="txt_ProductName" runat="server" Width="157px" Height="20px" CssClass="button"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_ProductName" runat="server" 
                            ControlToValidate="txt_ProductName" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </td>
                </tr>
                <tr>
                 <tr>
                    <td>
                        &nbsp;
                    </td>
                </tr>
                 <tr>
                    <td align="right" style="font-size:15px;">
                        Price:</td>
                    <td>
                        <asp:TextBox ID="txt_Price" runat="server" Width="157px" Height="20px" CssClass="button"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_Price" runat="server" 
                            ControlToValidate="txt_Price" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </td>
                </tr>
                    <td>
                        &nbsp;
                    </td>
                </tr>
                 <tr>
                    <td align="right" style="font-size:15px;">
                        GST(%):</td>
                    <td>
                        <asp:TextBox ID="txt_vat" runat="server" Width="157px" Height="20px" CssClass="button"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_vat" runat="server" 
                            ControlToValidate="txt_vat" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </td>
                </tr>
                <tr>
                    <td>
                        &nbsp;
                    </td>
                </tr>
                 <tr>
                    <td align="right" width="40%" style="font-size:15px;">
                        Denomination:</td>
                    <td>
                    <asp:DropDownList ID="ddl_Denomination" runat="server" Width="157px" CssClass="Dropdown" Height="40px">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfv_Denomination" runat="server" 
                            ControlToValidate="ddl_Denomination" Display="Dynamic" ErrorMessage="*" 
                            InitialValue="0"></asp:RequiredFieldValidator>
                       
                                            </td>
                </tr>
                 <tr>
                    <td>
                        &nbsp;
                    </td>
                </tr>
                <tr>
                    <td align="right" style="font-size:15px;">
                        MinQty(MSL):</td>
                    <td>
                        <asp:TextBox ID="txt_MinQty" runat="server" Width="157px" Height="20px" CssClass="button"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_MinQty" runat="server" 
                            ControlToValidate="txt_MinQty" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                    </td>
                    
                </tr>
                <tr>
                <td>
                &nbsp;
                </td>
                </tr>
                
                <tr>
                    <td align="right" height="10px" style="font-size:15px;">
                        Description:</td>
                    <td>
                      <asp:TextBox ID="txt_Description" runat="server" Width="157px" Height="20px" CssClass="button"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_Description" runat="server" ControlToValidate="txt_Description" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                    </td>
                    </tr>
                
                <tr>
                    <td>
                        &nbsp;
                    </td>
                                  
                    <td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:LinkButton ID="lbtn_add" runat="server" BorderStyle="None" 
                            CssClass="w3-button" onclick="lbtn_add_Click">Add</asp:LinkButton>
                        &nbsp;&nbsp;<asp:LinkButton ID="lbtn_update" runat="server" BorderStyle="None" 
                           CssClass="w3-button" onclick="lbtn_update_Click">Update</asp:LinkButton>&nbsp;&nbsp;
                        <asp:LinkButton ID="lbtn_cancel" runat="server" BorderStyle="None" 
                            CausesValidation="False" CssClass="w3-button" onclick="lbtn_cancel_Click">Cancel</asp:LinkButton>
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
                        <asp:LinkButton ID="lbtn_Item" runat="server" BorderStyle="None" 
                            CausesValidation="False" CssClass="w3-button"
                            onclick="lbtn_Item_Click">NewProduct.</asp:LinkButton>
                        &nbsp;&nbsp;
                        <asp:LinkButton ID="lbtn_DeleteItm" runat="server" CssClass="w3-button "
                          onclick="lbtn_DeleteItm_Click" 
                            CausesValidation="False">Delete</asp:LinkButton>
                    </td>
                </tr>
                <tr>
                    <td>
                        &nbsp;
                    </td>
                </tr>
                <tr>
                    <td style="text-align:center; height:20px; border:hidden; background-color:#DD0000; color:#FFFFFF; font-size:20px;"><strong>Product Master Detail.</strong></td>
                </tr>
                <tr>
                    <td height="5px">
                        </td>
                </tr>
                <tr>
                    <td>
                    <asp:GridView ID="gv_Item" runat="server" 
                        AllowSorting="True" AutoGenerateColumns="False" CellPadding="4" 
                        CssClass="Grid_Text" PageSize="20" 
                        Width="100%" DataKeyNames="stock_code" AllowPaging="True" 
                            onrowcreated="gv_Item_RowCreated" onrowdatabound="gv_Item_RowDataBound" 
                            onrowdeleting="gv_Item_RowDeleting" 
                            onselectedindexchanged="gv_Item_SelectedIndexChanged" 
                            onsorting="gv_Item_Sorting" 
                            onpageindexchanging="gv_Item_PageIndexChanging">
                        <RowStyle Height="20px" 
                            HorizontalAlign="Left" />
                        <AlternatingRowStyle BackColor="#C4C4C4" ForeColor="White" Font-Bold="true"/>
                        <Columns>
                            <%--<asp:BoundField HeaderText="Item Code" DataField="ItemCode" 
                                SortExpression="ItemCode"></asp:BoundField>--%>
                                <asp:TemplateField HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" HeaderStyle-ForeColor="white" HeaderStyle-BackColor="#005AAA">
                                <HeaderTemplate>
                                    <asp:CheckBox ID="chk" runat="server" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chk" runat="server" />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Item Code" SortExpression="stock_code" HeaderStyle-ForeColor="white" HeaderStyle-BackColor="#005AAA">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnk_ItemCode" runat="server" ForeColor="#08088A" 
                                                Text='<%# Eval("stock_code") %>' onclick="lnk_ItemCode_Click"></asp:LinkButton>
                                        </ItemTemplate>
                                </asp:TemplateField>

                            <asp:BoundField DataField="name" HeaderText="Item Name" 
                                InsertVisible="False" ReadOnly="True" SortExpression="name" HeaderStyle-ForeColor="white" HeaderStyle-BackColor="#005AAA" />
                            <asp:BoundField DataField="price" HeaderText="ItemGroupID" />
                            <asp:BoundField DataField="GST" HeaderText="Item Group" HeaderStyle-ForeColor="white" HeaderStyle-BackColor="#005AAA" 
                                SortExpression="ItemGrpName" />
                            <asp:BoundField DataField="denom" HeaderText="Item No" HeaderStyle-ForeColor="white" HeaderStyle-BackColor="#005AAA" />

                        <%--    <asp:TemplateField HeaderText="Manage By" HeaderStyle-ForeColor="white" HeaderStyle-BackColor="#005AAA">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chk_ManageBy" runat="server" 
                                        Checked='<%# Bind("des") %>' Enabled="false" />
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <asp:CheckBox ID="CheckBox1" runat="server" Checked='<%# Bind("status") %>' />
                                </EditItemTemplate>
                            </asp:TemplateField>--%>

                            <asp:BoundField DataField="Status" HeaderText="Status" />
                            <asp:ButtonField CommandName="Select" Text="Edit" />
                            <asp:ButtonField CommandName="Delete" Text="Delete" >
                                <ItemStyle Width="40px" />
                            </asp:ButtonField>
                      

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