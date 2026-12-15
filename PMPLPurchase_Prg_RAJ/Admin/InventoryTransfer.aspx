<%@ Page Language="C#" MasterPageFile="~/Admin/AdminPage.master" AutoEventWireup="true" CodeFile="InventoryTransfer.aspx.cs" Inherits="Admin_InventoryTransfer" Title="Inventory/GRPO Transfer" %>
<%--<%@ Register Src="~/Admin/UserControls/ucAssetMenu.ascx" TagPrefix="my" TagName="uc" %>
--%>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <script src="../js/JS_Utility.js" type="text/javascript"></script>
    <link href="../Css/dhtmlcalendar.css" rel="stylesheet" type="text/css" />
    <script src="../js/dhtmlcalendar.js" type="text/javascript"></script>
     <script type= "text/javascript">
function validate(isField){

splitDate = isField.value.split("/");
if (splitDate[2] && splitDate[2].length == 2){splitDate[2] = "20"+splitDate[2]}
refDate = new Date(splitDate[1]+"/"+splitDate[0]+"/"+splitDate[2]);
if(isField.value != "")
{
if (splitDate[1] < 1 || splitDate[1] > 12 || refDate.getDate() != splitDate[0] || splitDate[2].length != 4 || (!/^20/.test(splitDate[2])))
{
alert('Invalid date');
isField.value = ""; 
isField.focus();
}
}
}

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphAdmin" Runat="Server">
    <asp:UpdatePanel ID="Update1" runat="server">
    <ContentTemplate>
        <div>
            <table align="center" style="width: 100%;" cellpadding="0" class="text-font" cellspacing="0">
            <tr>
                <td>
                    <asp:RadioButtonList ID="RbtnLst_InvType" runat="server" 
                            RepeatDirection="Horizontal" AutoPostBack="True" 
                            onselectedindexchanged="RbtnLst_InvType_SelectedIndexChanged">
                    <asp:ListItem Selected="True">Inventory</asp:ListItem>
                    <asp:ListItem>GRPO</asp:ListItem>
                    </asp:RadioButtonList>
                </td>
            </tr>
            </table>
        </div>
        <div>
            <fieldset id="fldSetAddUpdate" runat="server">
                <legend class="Literal-text" id="ld" runat="server">
                <asp:Literal ID="ltl_Head" Text="Inventory Transfer From" runat="server" /></legend>
                <table align="center" style="width: 100%;" cellpadding="0" class="text-font" cellspacing="0">
                    <tr>
                        <td align="right" width="15%">&nbsp;</td>
                        <td>
                            
                        </td>
                    </tr>
                    <tr>
                        <td align="right" width="15%">
                            Location:</td>
                        <td>
                            <asp:DropDownList ID="ddl_Loc" runat="server" AutoPostBack="true" 
                                onselectedindexchanged="ddl_Loc_SelectedIndexChanged">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfv_locfrm" runat="server" 
                                ControlToValidate="ddl_Loc" Display="Dynamic" ErrorMessage="*" InitialValue="0"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            <asp:Label ID="lbl_Text" runat="server"></asp:Label>
                            : </td>
                        <td><asp:DropDownList ID="ddl_Store" runat="server" AutoPostBack="true" 
                                onselectedindexchanged="ddl_Store_SelectedIndexChanged"></asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfv_storefrm" runat="server" 
                                ControlToValidate="ddl_Store" Display="Dynamic" ErrorMessage="*" 
                                InitialValue="0"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            Items: </td>
                        <td>
                            <asp:DropDownList ID="ddl_Items" runat="server" AutoPostBack="True" 
                                onselectedindexchanged="ddl_Items_SelectedIndexChanged"></asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfv_item" runat="server" 
                                ControlToValidate="ddl_Items" Display="Dynamic" ErrorMessage="*" 
                                InitialValue="0"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td align="right">
                            &nbsp;</td>
                        <td>
                            
                        </td>
                    </tr>
                </table>
            </fieldset>
            <div>
            <table align="center" style="width: 100%;" cellpadding="0" cellspacing="0" class="text-font"><tr>
                <td align="center"><asp:Label ID="lbl_Msg" runat="server"></asp:Label></td></tr></table>
            </div>
        </div>
        <asp:Panel ID="pnl_inv" runat="server">
            <div>
                <table align="center" style="width: 100%;" cellpadding="0" cellspacing="0" class="text-font">
                    <tr>
                        <td>
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td align="right" width="20%">
                            Item Code: </td>
                        <td width="20%">
                            <asp:TextBox ID="txt_ItemCode" runat="server" MaxLength="50"></asp:TextBox>
                        </td>
                        <td align="right" width="20%">
                            <asp:Label ID="lbl_Text0" runat="server"></asp:Label>
                            : </td>
                        <td>
                            <asp:TextBox ID="txt_InventoryNo" runat="server" MaxLength="50"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td align="right" width="20%">
                            Item Name: </td>
                        <td width="20%">
                            <asp:TextBox ID="txt_ItemName" runat="server" MaxLength="50"></asp:TextBox>
                        </td>
                        <td align="right" width="20%">
                            ManageBy: </td>
                        <td>
                            <asp:CheckBox ID="chk_MSno" runat="server" Text="Serial No" />
                        </td>
                    </tr>
                    <tr>
                        <td align="right" width="20%">
                            Item Group: </td>
                        <td width="20%">
                            <asp:TextBox ID="txt_ItemGroup" runat="server" MaxLength="50"></asp:TextBox>
                        </td>
                        <td align="right" width="20%">
                            Item Quantity:</td>
                        <td>
                            <asp:TextBox ID="txt_Quantity" onkeypress="return keyRestrict(event,'1234567890')" runat="server" MaxLength="50"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td align="right" width="20%">
                            &nbsp;</td>
                        <td width="20%">
                            <asp:DropDownList ID="ddl_ItemStatus" runat="server" AutoPostBack="true">
                                <asp:ListItem Value="0">----Select------</asp:ListItem>
                                <asp:ListItem>Active</asp:ListItem>
                                <asp:ListItem>Inactive</asp:ListItem>
                                <asp:ListItem>Change</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td align="right" width="20%">
                            Transfer Quantity: </td>
                        <td>
                            <asp:TextBox ID="txt_TransQty" onkeypress="return keyRestrict(event,'1234567890')" runat="server" MaxLength="50"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfv_trnqty" runat="server" 
                                ControlToValidate="txt_TransQty" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
                    </tr>
                </table>
            </div>
            <div>
                <table align="center" cellpadding="0" cellspacing="0" class="style1">
                    <tr>
                        <td>
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td>
                        <asp:Panel ID="scroll_panel" ScrollBars="Both" Width="600px" runat="server">
                            <asp:GridView ID="GV_Details" runat="server" AutoGenerateColumns="False" 
                                Width="100%" onrowdatabound="GV_Details_RowDataBound" 
                                onrowcreated="GV_Details_RowCreated">
                                <Columns>
                                   
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:CheckBox id="chk_trans" Checked="true" runat="server"/>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="SerialNum">
                                        <ItemTemplate>
                                        <asp:TextBox ID="txt_SerialNum" MaxLength="50" Text='<%# Eval("SerialNum") %>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Item No">
                                        <ItemTemplate>
                                        <asp:TextBox ID="txt_MfrSrNum" MaxLength="50" Text='<%# Eval("MfrSerialNum") %>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Manufacturing Date">
                                        <ItemTemplate>
                                        <asp:TextBox ID="txt_MfrDate" MaxLength="50" onblur="validate(this)" ToolTip="Enter Date in dd/mm/YYYY format" Text='<%# Eval("MfrDate") %>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Expiry Date">
                                        <ItemTemplate>
                                        <asp:TextBox ID="txt_ExpiryDate" onblur="validate(this)" ToolTip="Enter Date in dd/mm/YYYY format" MaxLength="50" Text='<%# Eval("ExpiryDate") %>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Mfr Warranty Start Date">
                                        <ItemTemplate>
                                        <asp:TextBox ID="txt_MfrWarrStrDate" onblur="validate(this)" ToolTip="Enter Date in dd/mm/YYYY format" MaxLength="50" Text='<%# Eval("MfrWarantyStartDt") %>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Manufacturer">
                                        <ItemTemplate>
                                        <asp:TextBox ID="txt_Manufacturer" MaxLength="50" Text='<%# Eval("Manufactrer") %>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Mfr Warranty End Date">
                                        <ItemTemplate>
                                        <asp:TextBox ID="txt_MfrWarrEndDate" onblur="validate(this)" ToolTip="Enter Date in dd/mm/YYYY format" MaxLength="50" Text='<%# Eval("MfrWarantyEndDt") %>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="MakeType">
                                        <ItemTemplate>
                                        <asp:TextBox ID="txt_MakeType" MaxLength="50" Text='<%# Eval("MakeType") %>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Purchase Date">
                                        <ItemTemplate>
                                        <asp:TextBox ID="txt_purdate" onblur="validate(this)" ToolTip="Enter Date in dd/mm/YYYY format" MaxLength="50" Text='<%# Eval("PurchaseDate") %>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Invoice No">
                                        <ItemTemplate>
                                        <asp:TextBox ID="txt_InvoiceNo" MaxLength="30" Text='<%# Eval("InvoiceNo") %>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="InvoiceDate">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txt_InvoiceDate" runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Model NO">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txt_ModelNo" runat="server" Text='<%# Eval("ModelNo") %>'></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Config Detail">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txt_ConfigDetail" runat="server" 
                                                Text='<%# Eval("ConfigDetail") %>'></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Remarks">
                                        <ItemTemplate>
                                        <asp:TextBox ID="txt_Remarks" MaxLength="250" Text='<%# Eval("Remarks") %>' TextMode="MultiLine" runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="InvSerialID" DataField="InvSerialID" /> 
                                   <asp:BoundField HeaderText="SerialNum" DataField="SerialNum1" />                         
                                </Columns>
                            </asp:GridView>
                            </asp:Panel>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;</td>
                    </tr>
                </table>
            </div>
            <div>
                <fieldset id="fldSetAddUpdate1" runat="server">
                <legend class="Literal-text" id="Legend1" runat="server">
                <asp:Literal ID="Literal1" Text="Inventory Transfer To" runat="server" /></legend>
                    <table align="center" style="width: 100%;" cellpadding="0" class="text-font" cellspacing="0">
                        <tr>
                            <td align="right" width="15%">&nbsp;</td>
                            <td>&nbsp;</td>
                        </tr>
                        <tr>
                            <td align="right" width="15%">
                                Location:</td>
                            <td>
                                <asp:DropDownList ID="ddl_LocTo" runat="server" AutoPostBack="true" 
                                    onselectedindexchanged="ddl_LocTo_SelectedIndexChanged">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfv_locto" runat="server" 
                                    ControlToValidate="ddl_LocTo" Display="Dynamic" ErrorMessage="*" 
                                    InitialValue="0"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                Store: </td>
                            <td><asp:DropDownList ID="ddl_StoreTo" runat="server" AutoPostBack="true" 
                                  ></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfv_storeto" runat="server" 
                                    ControlToValidate="ddl_StoreTo" Display="Dynamic" ErrorMessage="*" 
                                    InitialValue="0"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                &nbsp;</td>
                            <td>
                                &nbsp;</td>
                        </tr>
                        </table>
                </fieldset>
                <table align="center" style="width: 100%;" cellpadding="0" class="text-font" cellspacing="0">
                <tr><td></td></tr>
                    <tr><td align="center">
                        <asp:LinkButton ID="lbtn_Transfer" runat="server" BorderStyle="None" 
                                CssClass="lnkSubmit" onclick="lbtn_Transfer_Click">Transfer</asp:LinkButton>
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:LinkButton ID="lbtn_Close" runat="server" BorderStyle="None" 
                                CssClass="lnkSubmit" onclick="lbtn_Close_Click" 
                            CausesValidation="False">Close</asp:LinkButton>
                    </td></tr>
                </table>
            </div>
        </asp:Panel>
    </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<%--<asp:Content ID="Content3" ContentPlaceHolderID="cphAdminLeft" Runat="Server">

    <my:uc ID="uc1" runat="server" />

</asp:Content>--%>