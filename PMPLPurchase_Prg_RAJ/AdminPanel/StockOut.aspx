<%@ Page Language="C#" MasterPageFile= "~/AdminPanel/MasterPage.master" AutoEventWireup="true" CodeFile="StockOut.aspx.cs" Inherits="Admin_Masters_ItemMaster" Title="Admin: Stock Master" %>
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
    <div style="border-right: solid 1px #808080; border-left: solid 1px#808080; border-bottom: solid 1px #808080; border-top: solid 1px #808080;">
        <div>
            <fieldset id="fldSetAddUpdate" runat="server">
            <div style=" background-color:#D9EAED; border-radius:2px;">
                </div>
                <legend id="ld" runat="server" class="Literal-text" style="color:#DD0000; background-color:#E8E8E8;">Stock Out/Update.</legend>
            </fieldset></div>
        <table bgcolor="#E8E8E8" class="text-font" style="width:100%;">
            <tr>
                <td align="right" height="10px"></td>
                <td></td>
            <tr>
                <td colspan="2">
                    <asp:Label ID="lbl_MsgN" runat="server" ForeColor="#ff0000" SkinID="RedLableSkin"></asp:Label>
                </td>
            </tr>

            <tr>
                <td align="right" style="font-size:15px;" width="30%">Source Location:</td>
                <td>
                    <asp:DropDownList ID="ddl_SourceLocation" runat="server" Width="250px" CssClass="Dropdown" Height="40px">
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="rfv_ddl_SourceLocation" runat="server" ControlToValidate="ddl_SourceLocation" Display="Dynamic" ErrorMessage="*" InitialValue="0"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td>&nbsp; </td>
            </tr>
            <tr>
                <td align="right" style="font-size:15px;">Destination Location:</td>
                <td>
                    <asp:DropDownList ID="ddl_DestinationLocation" runat="server" Width="250px" CssClass="Dropdown" Height="40px">
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="rfv_ddl_DestinationLocation" runat="server" ControlToValidate="ddl_DestinationLocation" Display="Dynamic" ErrorMessage="*" InitialValue="0"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td>&nbsp; </td>
            </tr>

            <tr style=" border-right: solid 1px #000000; border-top: solid 1px #000000; border-bottom: solid 1px #000000; border-left: solid 1px #000000; border-color:#D9EAED; background-color:#D9EAED;">
                <td>Product Category:<br />
                     <asp:DropDownList ID="ddl_ProductCategory" runat="server" CssClass="Dropdown" Height="40px" Width="250px" OnSelectedIndexChanged="ddl_ProductCategory_SelectedIndexChanged" AutoPostBack="true">
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="ddl_ProductCategory" Display="Dynamic" ErrorMessage="*" InitialValue="0" ValidationGroup="partNo"></asp:RequiredFieldValidator>
                </td>

                <td>Product Name:<br />
                    <asp:DropDownList ID="ddl_ProductCode" runat="server" CssClass="Dropdown" Height="40px" OnSelectedIndexChanged="ddl_ProductCode_SelectedIndexChanged" AutoPostBack="true" Width="500px">
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="rfv_ProductCode" runat="server" ControlToValidate="ddl_ProductCode" Display="Dynamic" ErrorMessage="*" ValidationGroup="partNo"></asp:RequiredFieldValidator>
                </td>
               <td></td>
               
            </tr>
            <tr style=" border-right: solid 1px #000000; border-top: solid 1px #000000; border-bottom: solid 1px #000000; border-left: solid 1px #000000; border-color:#D9EAED; background-color:#D9EAED;">
                 <td>Qty In Stock:<br />
                    <asp:TextBox ID="txt_QtyInStock" runat="server" Height="20px" Text="0" BackColor="#ffffcc" Enabled="false" CssClass="button" Width="157px"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfv_QtyInStock" runat="server" ControlToValidate="txt_QtyInStock" Display="Dynamic" ErrorMessage="*" ValidationGroup="partNo"></asp:RequiredFieldValidator>
                </td>
                <td>Qty In Transfer:<br />
                    <asp:TextBox ID="txt_QtyinTransfer" runat="server" CssClass="button" Height="20px" Width="157px"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfv_QtyinTransfer" runat="server" ControlToValidate="txt_QtyinTransfer" Display="Dynamic" ErrorMessage="*" ValidationGroup="partNo"></asp:RequiredFieldValidator>
                </td>
                <td>
                    <asp:Button ID="btn_Add" runat="server" OnClick="btn_Add_Click" Text="Add" ValidationGroup="partNo" />
                </td>
            </tr>

                <asp:GridView ID="GrdDetail" runat="server" AutoGenerateColumns="false" BackColor="White" BorderColor="#3366CC" onrowcommand="Grd_RowCommand" BorderStyle="None" BorderWidth="1px" CellPadding="4" Width="92%">
                    <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
                    <HeaderStyle BackColor="#003399" Font-Bold="True" ForeColor="#CCCCFF" />
                    <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
                    <RowStyle BackColor="White" ForeColor="#003399" />
                    <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                    <SortedAscendingCellStyle BackColor="#EDF6F6" />
                    <SortedAscendingHeaderStyle BackColor="#0D4AC4" />
                    <SortedDescendingCellStyle BackColor="#D6DFDF" />
                    <SortedDescendingHeaderStyle BackColor="#002876" />
                    <Columns>
                        <asp:TemplateField HeaderText="SNo">
                            <ItemTemplate>
                                <%# Container.DataItemIndex+1 %>
                            </ItemTemplate>
                            <ItemStyle Width="50px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="ItemName">
                            <ItemTemplate>
                                <asp:Label ID="ProductId" runat="server" Enabled="false" Visible="false" maxLength="50" Text='<%# Eval("ProductId") %>' Width="18%"></asp:Label>
                                <asp:Label ID="ProductCode" runat="server" Enabled="false" maxLength="250" Text='<%# Eval("ProductCode") %>' Width="58%"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="StockQuantity">
                            <ItemTemplate>
                                <asp:Label ID="Quantity" runat="server" Enabled="false" maxLength="20" Text='<%# Eval("Quantity") %>' Width="4%"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="TransferQuantity">
                            <ItemTemplate>
                                <asp:Label ID="TrnasferQuantity" runat="server" Enabled="false" maxLength="20" Text='<%# Eval("TrnasferQuantity") %>' Width="4%"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                         <asp:TemplateField HeaderText="Delete">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="LnkEdit" runat="server" CausesValidation="false" CssClass="grdedit" CommandName="De" CommandArgument='<%# Container.DataItemIndex %>'
                                                    Text="Delete"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </tr>
            <tr>
                <td>&nbsp; </td>
            </tr>
            <tr>
                <td align="right" style="font-size:15px;">Remarks:</td>
                <td>
                    <asp:TextBox ID="txt_remark" runat="server" CssClass="button" Height="100px" placeholder="Please Enter Your Remark....." Width="357px"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfv_remark" runat="server" ControlToValidate="txt_remark" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td align="right" height="10px" style="font-size:15px;">Received By:</td>
                <td>
                    <asp:TextBox ID="txt_receivedby" runat="server" CssClass="button" Height="20px" Width="157px"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfv_receivedby" runat="server" ControlToValidate="txt_receivedby" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td>&nbsp; </td>
            </tr>
            <tr>
                <td align="right" style="font-size:15px;">Issued By:</td>
                <td>
                    <asp:TextBox ID="txt_issuedby" runat="server" CssClass="button" Height="20px" Width="157px"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfv_issuedby" runat="server" ControlToValidate="txt_issuedby" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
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
                    <asp:LinkButton ID="lbtn_cancel" runat="server" BorderStyle="None" CausesValidation="False" CssClass="w3-button" onclick="lbtn_cancel_Click">Cancel</asp:LinkButton>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:LinkButton ID="btn_GenerateGatepass" runat="server" BorderStyle="None" CausesValidation="false" CssClass="w3-button" OnClick="btn_Generate_Click">Gen.GatePass</asp:LinkButton>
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
                <td>&nbsp; </td>
            </tr>
            <tr>
                <td style="text-align:center; height:20px; border:hidden; background-color:#DD0000; color:#FFFFFF; font-size:20px;"><strong>Stock Detail.</strong></td>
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
                            <asp:TemplateField HeaderStyle-BackColor="#005AAA" HeaderStyle-ForeColor="white" HeaderText="Item Code" SortExpression="ItemCode">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnk_ItemCode" runat="server" ForeColor="#08088A" onclick="lnk_ItemCode_Click" Text='<%# Eval("ItemCode") %>'></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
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
        </div>
    </ContentTemplate>
</asp:UpdatePanel>
</asp:Content>
<%--<asp:Content ID="Content3" ContentPlaceHolderID="cphAdminLeft" Runat="Server">

    <my:uc ID="uc1" runat="server" />

</asp:Content>--%>