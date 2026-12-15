<%@ Page Language="C#" MasterPageFile="~/AdminPanel/MasterPage.master" AutoEventWireup="true" CodeFile="Vendor.aspx.cs" Inherits="Admin_Masters_Vendor" Title="Admin: Vendor Master" %>
<%@ Register assembly="IdeaSparx.CoolControls.Web" namespace="IdeaSparx.CoolControls.Web" tagprefix="cc1" %>
<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="cc2" %>
<%--<%@ Register Src="~/Admin/UserControls/ucAdmin.ascx" TagPrefix="my" TagName="uc" %>
--%>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<link href="../../Css/Utility.css" rel="stylesheet" type="text/css" />
<script src= "../../js/JS_Utility.js" type="text/javascript"></script>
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
function WatermarkFocus(txtElem) 
{
 if (txtElem.value == "FIRST NAME") txtElem.value = '';
 else if (txtElem.value == "MIDDLE NAME") txtElem.value = '';
 else if (txtElem.value == "LAST NAME") txtElem.value = '';
}

function WatermarkBlur(txtElem,tmp)
{
//alert(tmp);
    if(tmp=='F')
    {
        if (txtElem.value == '') txtElem.value = "FIRST NAME";
    }
    else if(tmp=='M')
    {
        if (txtElem.value == '') txtElem.value = "MIDDLE NAME";
    }
    else if(tmp=='L')
    {
        if (txtElem.value == '') txtElem.value = "LAST NAME";
    } 
}
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
        <div >
            <fieldset id="fldSetAddUpdate" runat="server" >
                <legend class="Literal-text" id="ld" runat="server"><asp:Literal ID="ltl_Head" Text="Add Vendor" runat="server"/></legend>
                <table style="width: 100%;" class="text-font" bgcolor="#E8E8E8">
                    <tr>
                        <td align="right" width="18%">
                            &nbsp;</td>
                        <td align="left" width="35%" height="10px">
                            &nbsp;</td>
                        <td align="right" width="10%">
                            &nbsp;</td>
                        <td align="left" width="35%">
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td align="right" class="td-bg" width="18%">
                            Vendor Info&nbsp;&nbsp;
                        </td>
                        <td align="left">
                            &nbsp;</td>
                        <td align="right">
                            &nbsp;</td>
                        <td align="left">
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td align="right">
                            &nbsp;</td>
                        <td align="left">
                            &nbsp;</td>
                        <td align="right">
                            &nbsp;</td>
                        <td align="left">
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td align="right">
                            Vendor Name:
                        </td>
                        <td align="left">
                            <asp:TextBox ID="txt_VendorName" runat="server" CssClass="button" Width="210px" MaxLength="50"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfv_VendorName" runat="server" 
                                ControlToValidate="txt_VendorName" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                     </td>
                    </tr>
                    <tr>
                    <td>&nbsp;</td>
                    </tr>
                    <tr>
                        <td align="right">
                            Email:&nbsp;
                        </td>
                        <td align="left">
                            <asp:TextBox ID="txt_Email" runat="server" CssClass="button" MaxLength="50"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfv_Email" runat="server" 
                                ControlToValidate="txt_Email" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                    <td>
                    &nbsp;
                    </td>
                    </tr>
                    <tr>
                        <td align="right">
                            Phone No:</td>
                        <td align="left">
                        <asp:TextBox ID="txt_PhoneNo" runat="server" CssClass="button" MaxLength="50"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfv_PhoneNo" runat="server" 
                                ControlToValidate="txt_PhoneNo" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                    </tr>
                    <tr>
                    <td>
                    &nbsp;
                    </td>
                    </tr>
                    <tr>
                        <td align="right">
                            Contact Person Name :</td>
                        <td align="left">
                          <asp:TextBox ID="txt_ContactName" runat="server" CssClass="button" MaxLength="50"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfv_ContactName" runat="server" 
                                ControlToValidate="txt_ContactName" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </td>
                        <td align="right">
                            &nbsp;</td>
                        <td align="left">
                            &nbsp;</td>
                    </tr>
                    <tr>
                    <td>
                    &nbsp;
                    </td>
                    </tr>
                     <tr>
                        <td align="right">
                            Address :</td>
                        <td align="left">
                          <asp:TextBox ID="txt_Address" runat="server" CssClass="Dropdown" pleaceholder="Please Fill Address...." MaxLength="50" TextMode="MultiLine" Height="80px" Width="300px" SkinID="TxtMulti"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfv_Address" runat="server" 
                                ControlToValidate="txt_Address" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </td>
                        <td align="right">
                            &nbsp;</td>
                        <td align="left">
                            &nbsp;</td>
                    </tr>
                    <tr>
                  <td>
                  &nbsp;
                  </td>
                    </tr>
                     <tr>
                        <td align="right">
                            City :</td>
                        <td align="left">
                          <asp:TextBox ID="txt_City" runat="server" CssClass="button" MaxLength="50"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfv_City" runat="server" 
                                ControlToValidate="txt_City" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                        </td>
                        <td align="right">
                            &nbsp;</td>
                        <td align="left">
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td align="right">
                            &nbsp;</td>
                        <td align="left">
                            &nbsp;</td>
                        <td align="right">
                            &nbsp;</td>
                        <td align="left">
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td align="right">
                            &nbsp;</td>
                        <td align="left">
                            &nbsp;</td>
                        <td align="right">
                            &nbsp;</td>
                        <td align="left">
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;</td>
                        <td align="left">
                            <asp:LinkButton ID="lbtn_Add" runat="server" BorderStyle="None" 
                                CssClass="lnkSubmit" onclick="lbtn_Add_Click">Add</asp:LinkButton>
                            &nbsp;&nbsp;<asp:LinkButton ID="lbtn_Update" runat="server" BorderStyle="None" 
                                CssClass="lnkSubmit" onclick="lbtn_Update_Click">Update</asp:LinkButton>&nbsp;&nbsp;<asp:LinkButton ID="lbtn_Cancel" runat="server" BorderStyle="None" 
                                CausesValidation="False" CssClass="lnkSubmit" onclick="lbtn_Cancel_Click">Cancel</asp:LinkButton></td>
                        <td>
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;</td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                </table>
            </fieldset>
            <fieldset id="fldSetSearch" runat="server" >
                <legend class="Literal-text" id="Legend1" runat="server">
                    <asp:Literal ID="ltl_Head1" 
                        Text="Search Vendor" runat="server"/></legend>
                <table style="width: 100%;" class="text-font" bgcolor="#E8E8E8">
                    <tr>
                        <td align="right" class="td-bg" width="18%">
                            Vendor Info&nbsp;&nbsp;
                        </td>
                        <td align="left" width="35%">
                            &nbsp;</td>
                        <td align="right" width="10%">
                            &nbsp;</td>
                        <td align="left" width="35%">
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td align="right">
                            &nbsp;</td>
                        <td align="left">
                            &nbsp;</td>
                        <td align="right">
                            &nbsp;</td>
                        <td align="left">
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td align="right">
                            Vendor Name:
                        </td>
                        <td align="left">
                            <asp:TextBox ID="txt_SearchName" runat="server" AutoPostBack="True" 
                                MaxLength="150" ontextchanged="txt_SearchName_TextChanged" Width="200px"></asp:TextBox>
                            <cc2:AutoCompleteExtender ID="txt_SearchName_AutoCompleteExtender" 
                                runat="server" CompletionInterval="50" 
                                CompletionListHighlightedItemCssClass="HighlightRow" 
                                CompletionListItemCssClass="AutoSearchItem" DelimiterCharacters="" 
                                Enabled="True" MinimumPrefixLength="1" ServiceMethod="GetVendorName" 
                                ServicePath="~/wsHelpDesk.asmx" TargetControlID="txt_SearchName">
                            </cc2:AutoCompleteExtender>
                        </td>
                        <td align="right">
                            &nbsp;</td>
                        <td align="left">
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td align="right">
                            Vendor Code:&nbsp;
                        </td>
                        <td align="left">
                            <asp:TextBox ID="txt_SearchCode" runat="server" MaxLength="50"></asp:TextBox>
                        </td>
                        <td align="right">
                            &nbsp;</td>
                        <td align="left">
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;</td>
                        <td align="left">
                            &nbsp;</td>
                        <td align="right">
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;</td>
                        <td align="left">
                            <asp:LinkButton ID="lbtn_Search" runat="server" BorderStyle="None" 
                                CssClass="lnkSubmit" onclick="lbtn_Search_Click">Search</asp:LinkButton>
                            &nbsp;&nbsp;&nbsp;&nbsp;<asp:LinkButton ID="lbtn_SearchCancel" runat="server" BorderStyle="None" 
                                CausesValidation="False" CssClass="lnkSubmit" 
                                onclick="lbtn_SearchCancel_Click">Cancel</asp:LinkButton>&nbsp;&nbsp;
                            </td>
                        <td>
                            &nbsp;</td>
                        <td>
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;</td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            &nbsp;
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
                
                <tr id="btnfalse" runat="server">
                    <td align="left" height="25px">
                        &nbsp;<asp:LinkButton ID="lbtn_NewVendor" runat="server" BorderStyle="None" 
                            CausesValidation="False" CssClass="New-Button" Font-Bold="True" 
                            Height="20px" Width="80px" onclick="lbtn_NewVendor_Click">&nbsp;&nbsp;New Vendor</asp:LinkButton>&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:LinkButton ID="lbtn_SearchCustomer" runat="server" 
                            CausesValidation="False" CssClass="New-Button" Height="20px" 
                            onclick="lbtn_SearchCustomer_Click" Width="80px">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Search</asp:LinkButton>
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:LinkButton ID="lbtn_DeleteVendor" runat="server" CssClass="New-Button" 
                            Height="20px" onclick="lbtn_DeleteVendor_Click" Width="80px" 
                            CausesValidation="False">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Delete</asp:LinkButton></td>
                </tr>
                <tr>
                    <td height="20px" align="center" bgcolor="#CCCCFF"><strong>Vendor Details</strong></td>
                </tr>
                <tr>
                    <td>
                        <cc1:CoolGridView ID="gv_Vendor" runat="server" AllowPaging="True" 
                            AllowSorting="True" AutoGenerateColumns="False" DataKeyNames="VendorName" 
                            HorizontalAlign="Left" onrowcreated="gv_Vendor_RowCreated1" 
                            onrowdatabound="gv_Vendor_RowDataBound1" onrowdeleting="gv_Vendor_RowDeleting1" 
                            onselectedindexchanged="gv_Vendor_SelectedIndexChanged1" 
                            onsorting="gv_Vendor_Sorting1" PageSize="35" Width="980px" Height="300px" 
                            onpageindexchanging="gv_Vendor_PageIndexChanging1">
                            <HeaderStyle BackColor="#1D5978" Font-Bold="False" Font-Size="13px" 
                                ForeColor="White" HorizontalAlign="Left" VerticalAlign="Middle" />
                             <Columns>
                            <asp:TemplateField HeaderStyle-Width="20px" HeaderStyle-Wrap="false" ItemStyle-HorizontalAlign="Left">
                                <HeaderTemplate>
                                    <asp:CheckBox ID="chk" runat="server" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chk" runat="server" />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="VendorName" DataField="VendorName"></asp:BoundField>
                             <asp:TemplateField HeaderText="ContactPerson" SortExpression="ContactPerson">
                                        <ItemTemplate>
                                        <%--    <asp:LinkButton ID="lnk_VendCode" runat="server" ForeColor="#08088A" 
                                                Text='<%# Eval("ContactPerson") %>' onclick="lnk_VendCode_Click"></asp:LinkButton>--%>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                            <%--<asp:BoundField DataField="VendCode" HeaderText="Vendor Code" 
                                InsertVisible="False" ReadOnly="True" SortExpression="VendCode" /> --%>                               
                            <asp:BoundField DataField="Email" HeaderText="Email" 
                                SortExpression="Email" />
                                  <asp:BoundField DataField="Email" HeaderText="Email" 
                                SortExpression="Email" />
                                  <asp:BoundField DataField="VendorName" HeaderText="VendorName" 
                                SortExpression="VendorName" />
                                  <asp:BoundField DataField="Address" HeaderText="Address" 
                                SortExpression="Address" />
                                    <asp:BoundField DataField="Email" HeaderText="Email" 
                                SortExpression="Email" />
                                 <asp:BoundField DataField="ContactPerson" HeaderText="ContactPerson" 
                                SortExpression="ContactPerson" />
                            <asp:BoundField DataField="PhoneNo" HeaderText="PhoneNo" 
                                SortExpression="PhoneNo" />
                                 
                           <%-- <asp:BoundField DataField="PANNo" HeaderText="PANNo" 
                                SortExpression="PANNo" />
                            <asp:BoundField DataField="STNo" HeaderText="STNo" 
                                SortExpression="STNo" />
                            <asp:BoundField DataField="FullPerson1" HeaderText="Contact Person" 
                                SortExpression="FullPerson1" />
                            <asp:BoundField DataField="Mobile1" HeaderText="Mobile" 
                                SortExpression="Mobile1" />
                            <asp:BoundField DataField="LandLineNo1" HeaderText="Landline No" 
                                SortExpression="LandLineNo1" />
                            <asp:BoundField DataField="EmailID1" HeaderText="Email ID" 
                                SortExpression="EmailID1" />
                            <asp:BoundField DataField="FullPerson2" HeaderText="Contact Person2" />
                            <asp:BoundField DataField="Mobile2" HeaderText="Mobile 2" />
                            <asp:BoundField DataField="LandLineNo2" HeaderText="Landline No2" />
                            <asp:BoundField DataField="EmailID2" HeaderText="EmailID2" />--%>
                            <asp:BoundField DataField="Status" HeaderText="Status" />
                            <asp:ButtonField CommandName="Select" Text="Edit" />
                            <asp:ButtonField CommandName="Delete" Text="Delete" >
                                <ItemStyle Width="40px" />
                            </asp:ButtonField>
                            <asp:ButtonField CommandName="Delete" Text="Put In" />
                   <%--         <asp:BoundField DataField="OthAdd" HeaderText="Other Add" />
                            <asp:BoundField DataField="Person1MN" HeaderText="Person1MN" />
                            <asp:BoundField DataField="Person1LN" HeaderText="Person1LN" />
                            <asp:BoundField DataField="Person2MN" HeaderText="Person2MN" />
                            <asp:BoundField DataField="Person2LN" HeaderText="Person2LN" />
                             <asp:BoundField DataField="ContPerson1" HeaderText="ContPerson1" />
                            <asp:BoundField DataField="ContPerson2" HeaderText="ContPerson2" />--%>
                        </Columns>
                            <boundarystyle bordercolor="Gray" borderstyle="Solid" borderwidth="1px" />
                        </cc1:CoolGridView>
                    </td>
                </tr>
            </table>
        </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<%--<asp:Content ID="Content3" ContentPlaceHolderID="cphAdminLeft" Runat="Server">

    <my:uc ID="uc1" runat="server" />

</asp:Content>--%>