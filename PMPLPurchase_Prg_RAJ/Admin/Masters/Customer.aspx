<%@ Page Language="C#" MasterPageFile="~/Admin/Masters/AdminMaster.master" AutoEventWireup="true"
    CodeFile="Customer.aspx.cs" Inherits="Admin_Masters_Customer" Title="Admin: Supplier Master" %>

<%@ Register Assembly="IdeaSparx.CoolControls.Web" Namespace="IdeaSparx.CoolControls.Web"
    TagPrefix="cc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc2" %>
<%--<%@ Register Src="~/Admin/UserControls/ucAdmin.ascx" TagPrefix="my" TagName="uc" %>
--%>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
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
<asp:Content ID="Content2" ContentPlaceHolderID="cphAdmin" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div>
                <fieldset id="fldSetAddUpdate" runat="server">
                    <legend class="Literal-text" id="ld" runat="server">
                        <asp:Literal ID="ltl_Head" Text="Add Customer" runat="server" /></legend>
                    <table style="width: 100%;" class="text-font" bgcolor="#E8E8E8">
                        <tr>
                            <td align="right" class="td-bg" width="18%">
                                Customer Info&nbsp;&nbsp;
                            </td>
                            <td align="left" width="35%">
                                &nbsp;
                            </td>
                            <td align="right" width="10%">
                                &nbsp;
                            </td>
                            <td align="left" width="35%">
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                &nbsp;
                            </td>
                            <td align="left">
                                &nbsp;
                            </td>
                            <td align="right">
                                &nbsp;
                            </td>
                            <td align="left">
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                Customer Code:
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txt_SuppCode" runat="server" MaxLength="50"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfv_SuppCode" runat="server" ControlToValidate="txt_SuppCode"
                                    Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                            </td>
                            <td align="right">
                                TINNo:
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txt_Tinno" runat="server" MaxLength="20"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                Customer Name:&nbsp;
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txt_SuppName" runat="server" MaxLength="50"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfv_SuppName" runat="server" ControlToValidate="txt_SuppName"
                                    Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                            </td>
                            <td align="right">
                                PANNo:
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txt_Panno" runat="server"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                Address:
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txt_Address" runat="server" MaxLength="150" TextMode="MultiLine"
                                    Height="50px" SkinID="TxtMulti"></asp:TextBox>
                            </td>
                            <td align="right">
                                STNo:
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txt_STNo" runat="server" MaxLength="20"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                Other:
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txt_OthAdd" runat="server" Height="50px" MaxLength="150" SkinID="TxtMulti"
                                    TextMode="MultiLine"></asp:TextBox>
                            </td>
                            <td align="right">
                                &nbsp;
                            </td>
                            <td align="left">
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                            <td align="left">
                                &nbsp;
                            </td>
                            <td align="right">
                            </td>
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                            <td align="left">
                                &nbsp;
                            </td>
                            <td align="right">
                                &nbsp;
                            </td>
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td align="right" class="td-bg" width="18%">
                                Customer Contacts&nbsp;&nbsp;
                            </td>
                            <td align="left">
                                &nbsp;
                            </td>
                            <td align="right">
                                &nbsp;
                            </td>
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                            <td align="left">
                                &nbsp;
                            </td>
                            <td align="right">
                                &nbsp;
                            </td>
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                Person1:
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txt_ContPer1" runat="server" MaxLength="50" Width="80px"></asp:TextBox>
                                <asp:TextBox ID="txt_ContPer1_MName" runat="server" MaxLength="50" Width="80px"></asp:TextBox>
                                <asp:TextBox ID="txt_ContPer1_LName" runat="server" MaxLength="50" Width="80px"></asp:TextBox>
                            </td>
                            <td align="right">
                                Person2:
                            </td>
                            <td>
                                <asp:TextBox ID="txt_ContPer2" runat="server" MaxLength="50" Width="80px"></asp:TextBox>
                                <asp:TextBox ID="txt_ContPer2_MName" runat="server" MaxLength="50" Width="80px"></asp:TextBox>
                                <asp:TextBox ID="txt_ContPer2_LName" runat="server" MaxLength="50" Width="80px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                Mobile1:
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txt_Mobile1" onkeypress="return keyRestrict(event,'+-1234567890')" runat="server" MaxLength="15"></asp:TextBox>
                            </td>
                            <td align="right">
                                Mobile2:
                            </td>
                            <td>
                                <asp:TextBox ID="txt_Mobile2"  onkeypress="return keyRestrict(event,'+-1234567890')" runat="server" MaxLength="15"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                Landline No1:
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txt_Landline1" runat="server" onkeypress="return keyRestrict(event,'+-1234567890')" MaxLength="20"></asp:TextBox>
                            </td>
                            <td align="right">
                                Landline No2:
                            </td>
                            <td>
                                <asp:TextBox ID="txt_Landline2" runat="server" onkeypress="return keyRestrict(event,'+-1234567890')" MaxLength="50"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                EmailID1:
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txt_EmailID1" runat="server" MaxLength="60"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="rv_EmailID1" runat="server" 
                                    ControlToValidate="txt_EmailID1" Display="Dynamic" 
                                    ErrorMessage="Invalid Email-ID" 
                                    ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                            </td>
                            <td align="right">
                                Email ID2:
                            </td>
                            <td>
                                <asp:TextBox ID="txt_EmailID2" runat="server" MaxLength="60"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="rv_EmailID2" runat="server" 
                                    ControlToValidate="txt_EmailID2" Display="Dynamic" 
                                    ErrorMessage="Invalid Email-ID" 
                                    ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                            <td align="left">
                                &nbsp;
                            </td>
                            <td align="right">
                                &nbsp;
                            </td>
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                            <td align="left">
                                &nbsp;
                            </td>
                            <td align="right">
                                &nbsp;
                            </td>
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                            <td align="left">
                                <asp:LinkButton ID="lbtn_Add" runat="server" BorderStyle="None" CssClass="lnkSubmit"
                                    OnClick="lbtn_Add_Click">Add</asp:LinkButton>
                                &nbsp;&nbsp;<asp:LinkButton ID="lbtn_Update" runat="server" BorderStyle="None" CssClass="lnkSubmit"
                                    OnClick="lbtn_Update_Click">Update</asp:LinkButton>
                                &nbsp;&nbsp;<asp:LinkButton ID="lbtn_Cancel" runat="server" BorderStyle="None" CausesValidation="False"
                                    CssClass="lnkSubmit" OnClick="lbtn_Cancel_Click">Cancel</asp:LinkButton>
                                &nbsp;&nbsp;
                            </td>
                            <td>
                                &nbsp;
                            </td>
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                            <td>
                                &nbsp;
                            </td>
                            <td>
                                &nbsp;
                            </td>
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                    </table>
                </fieldset>
                <fieldset id="fldSetSearch" runat="server">
                    <legend class="Literal-text" id="Legend1" runat="server">
                        <asp:Literal ID="ltl_Head1" Text="Search Customer" runat="server" /></legend>
                    <table style="width: 100%;" class="text-font" bgcolor="#E8E8E8">
                        <tr>
                            <td align="right" class="td-bg" width="18%">
                                Customer Info&nbsp;&nbsp;
                            </td>
                            <td align="left" width="35%">
                                &nbsp;
                            </td>
                            <td align="right" width="10%">
                                &nbsp;
                            </td>
                            <td align="left" width="35%">
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                &nbsp;
                            </td>
                            <td align="left">
                                &nbsp;
                            </td>
                            <td align="right">
                                &nbsp;
                            </td>
                            <td align="left">
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                Customer Name:
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txt_SearchName" runat="server" AutoPostBack="True" MaxLength="150"
                                    OnTextChanged="txt_SearchName_TextChanged" Width="200px"></asp:TextBox>
                                <cc2:AutoCompleteExtender ID="txt_SearchName_AutoCompleteExtender" runat="server"
                                    CompletionInterval="50" CompletionListHighlightedItemCssClass="HighlightRow"
                                    CompletionListItemCssClass="AutoSearchItem" DelimiterCharacters="" Enabled="True"
                                    MinimumPrefixLength="1" ServiceMethod="GetSuppName" ServicePath="~/wsHelpDesk.asmx"
                                    TargetControlID="txt_SearchName">
                                </cc2:AutoCompleteExtender>
                            </td>
                            <td align="right">
                                &nbsp;
                            </td>
                            <td align="left">
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                Customer Code:&nbsp;
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txt_SearchCode" runat="server" MaxLength="50"></asp:TextBox>
                            </td>
                            <td align="right">
                                &nbsp;
                            </td>
                            <td align="left">
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                            <td align="left">
                                &nbsp;
                            </td>
                            <td align="right">
                                &nbsp;
                            </td>
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                            <td align="left">
                                <asp:LinkButton ID="lbtn_Search" runat="server" BorderStyle="None" CssClass="lnkSubmit"
                                    OnClick="lbtn_Search_Click">Search</asp:LinkButton>
                                &nbsp;&nbsp;&nbsp;&nbsp;<asp:LinkButton ID="lbtn_SearchCancel" runat="server" BorderStyle="None"
                                    CausesValidation="False" CssClass="lnkSubmit" OnClick="lbtn_SearchCancel_Click">Cancel</asp:LinkButton>
                                &nbsp;&nbsp;
                            </td>
                            <td>
                                &nbsp;
                            </td>
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                            <td>
                                &nbsp;
                            </td>
                            <td>
                                &nbsp;
                            </td>
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                    </table>
                </fieldset>
                <table style="width: 100%;" class="text-font">
                    <tr>
                        <td align="center" height="20px">
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td align="center" height="20px">
                            <asp:Label ID="lbl_Msg" runat="server" SkinID="RedLableSkin"></asp:Label>
                        </td>
                    </tr>
                    <tr id="btnfalse" runat="server">
                        <td align="left" height="25px">
                            &nbsp;<asp:LinkButton ID="lbtn_NewSupplier" runat="server" BorderStyle="None" CausesValidation="False"
                                CssClass="New-Button" Font-Bold="True" Height="20px" Width="100px" OnClick="lbtn_NewSupplier_Click">&nbsp;New Customer</asp:LinkButton>
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:LinkButton ID="lbtn_SearchCustomer" runat="server"
                                CssClass="New-Button" Height="20px" OnClick="lbtn_SearchCustomer_Click" Width="80px"
                                CausesValidation="False">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Search</asp:LinkButton>
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:LinkButton ID="lbtn_DeleteCustomer" runat="server" CssClass="New-Button" Height="20px"
                                OnClick="lbtn_DeleteCustomer_Click" Width="80px" CausesValidation="False">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Delete</asp:LinkButton>
                        </td>
                    </tr>
                    <tr>
                        <td height="20px" align="center" bgcolor="#CCCCFF">
                            <strong>Customer Details</strong>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <cc1:CoolGridView ID="gv_Supplier" runat="server" AllowPaging="True" AllowSorting="True"
                                AutoGenerateColumns="False" DataKeyNames="SuppID" HorizontalAlign="Left" OnPageIndexChanging="gv_Supplier_PageIndexChanging1"
                                OnRowCreated="gv_Supplier_RowCreated1" OnRowDataBound="gv_Supplier_RowDataBound1"
                                OnRowDeleting="gv_Supplier_RowDeleting1" OnSelectedIndexChanged="gv_Supplier_SelectedIndexChanged1"
                                OnSorting="gv_Supplier_Sorting1" PageSize="35" Width="980px" Height="300px">
                                <HeaderStyle BackColor="#1D5978" Font-Bold="False" Font-Size="13px" ForeColor="White"
                                    HorizontalAlign="Left" VerticalAlign="Middle" />
                                <Columns>
                                    <asp:TemplateField HeaderStyle-HorizontalAlign="Center"  HeaderStyle-Width="20px" ItemStyle-HorizontalAlign="Center">
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="chk" runat="server" />
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chk" runat="server" />
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="SuppID" DataField="SuppID">
                                        <ItemStyle HorizontalAlign="Justify" VerticalAlign="Middle" />
                                    </asp:BoundField>
                                    <asp:TemplateField HeaderText="Customer Code" SortExpression="SuppCode">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnk_SuppCode" runat="server" ForeColor="#08088A" 
                                                Text='<%# Eval("SuppCode") %>' onclick="lnk_SuppCode_Click"></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <%--<asp:BoundField DataField="SuppCode" HeaderText="Customer Code" 
                                InsertVisible="False" ReadOnly="True" SortExpression="SuppCode" >
                                <ItemStyle HorizontalAlign="Justify" VerticalAlign="Middle" />
                                 </asp:BoundField>--%>
                                    <asp:BoundField DataField="SuppName" HeaderText="Customer Name" SortExpression="SuppName">
                                        <ItemStyle HorizontalAlign="Justify" VerticalAlign="Middle" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="Address" HeaderText="Address" SortExpression="Address">
                                        <ItemStyle HorizontalAlign="Justify" VerticalAlign="Middle" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="TINNo" HeaderText="TINNo" SortExpression="TINNo">
                                        <ItemStyle HorizontalAlign="Justify" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="PANNo" HeaderText="PANNo" SortExpression="PANNo">
                                        <ItemStyle HorizontalAlign="Justify" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="STNo" HeaderText="STNo" SortExpression="STNo">
                                        <ItemStyle HorizontalAlign="Justify" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="FullPerson1" HeaderText="Contact Person" SortExpression="FullPerson1">
                                        <ItemStyle HorizontalAlign="Justify" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="Mobile1" HeaderText="Mobile" SortExpression="Mobile1" />
                                    <asp:BoundField DataField="LandLineNo1" HeaderText="LandLine No" SortExpression="LandLineNo1" />
                                    <asp:BoundField DataField="EmailID1" HeaderText="Email ID" SortExpression="EmailID1" />
                                    <asp:BoundField DataField="FullPerson2" HeaderText="Contact Person2" SortExpression="FullPerson2" />
                                    <asp:BoundField DataField="Mobile2" HeaderText="Mobile2" SortExpression="Mobile2" />
                                    <asp:BoundField DataField="LandLineNo2" HeaderText="LandLineNo2" SortExpression="LandLineNo2" />
                                    <asp:BoundField DataField="EmailID2" HeaderText="EmailID2" SortExpression="EmailID2" />
                                    <asp:BoundField DataField="Status" HeaderText="Status" />
                                    <asp:ButtonField CommandName="Select" Text="Edit" />
                                    <asp:ButtonField CommandName="Delete" Text="Delete">
                                        <ItemStyle Width="40px" />
                                    </asp:ButtonField>
                                    <asp:ButtonField CommandName="Delete" Text="Put In" />
                                    <asp:BoundField DataField="OthAdd" HeaderText="Other Add" />
                                    <asp:BoundField DataField="Person1MN" HeaderText="Person1MN" />
                                    <asp:BoundField DataField="Person1LN" HeaderText="Person1LN" />
                                    <asp:BoundField DataField="Person2MN" HeaderText="Person2MN" />
                                    <asp:BoundField DataField="Person2LN" HeaderText="Person2LN" />
                                    <asp:BoundField DataField="ContPerson1" HeaderText="ContPerson1" />
                                    <asp:BoundField DataField="ContPerson2" HeaderText="ContPerson2" />
                                </Columns>
                                <BoundaryStyle BorderColor="Gray" BorderStyle="Solid" BorderWidth="1px" />
                            </cc1:CoolGridView>
                        </td>
                    </tr>
                </table>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<%--<asp:Content ID="Content3" ContentPlaceHolderID="cphAdminLeft" Runat="Server">
    <%@ Register Src="~/Admin/UserControls/ucAdmin.ascx" TagPrefix="my" TagName="uc" %>
</asp:Content>--%>