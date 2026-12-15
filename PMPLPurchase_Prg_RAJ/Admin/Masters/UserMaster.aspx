<%@ Page Language="C#" MasterPageFile="~/Admin/Masters/AdminMaster.master" AutoEventWireup="true"
    CodeFile="UserMaster.aspx.cs" Inherits="Admin_Masters_UserMaster" Title="Admin: User Master" %>

<%@ Register Assembly="IdeaSparx.CoolControls.Web" Namespace="IdeaSparx.CoolControls.Web"
    TagPrefix="cc1" %>
<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="cc2" %>
<%--<%@ Register Src="~/Admin/UserControls/ucAdmin.ascx" TagPrefix="my" TagName="uc" %>
--%>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
<link href="../../Css/Utility.css" rel="stylesheet" type="text/css" />
  <script src= "../../js/JS_Utility.js" type="text/javascript"></script>
    <script type="text/javascript">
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
        function OneTextToOther() 
        {
            var first = document.getElementById('<%= txt_EmpCode.ClientID %>').value;
            document.getElementById('<%= txt_UserName.ClientID %>').value = first;
            var second=document.getElementById('<%= txt_UserName.ClientID %>');
            second.readOnly =true;    
            
        }  

     </script>

    <script language="javascript" type="text/javascript">
          function ChangeValue(ddl,txt,txt1)     
          {        
               var txt=document.getElementById(txt);
               var txt1=document.getElementById(txt1);      
               var dval= ddl.options[ddl.selectedIndex].value; 
                 if(dval=="EMP")      
                 {  
                    txt.value="123456";
                    txt1.value="123456";
                    txt.readOnly =true; 
                    txt1.readOnly =true;    
                 }
                 else
                 {
                  txt.value="";
                  txt1.value="";
                  txt.readOnly =false; 
                  txt1.readOnly =false;    
                 }                         
          } 
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphAdmin" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div align="center">
                <fieldset id="fldSetAddUpdate" runat="server">
                    <legend class="Literal-text">
                        <asp:Literal ID="ltl_Head" Text="Add User" runat="server" /></legend>
                    <table style="width: 100%;" class="text-font" bgcolor="#E8E8E8">
                        <tr>
                            <td align="right" width="18%">
                                &nbsp;
                            </td>
                            <td align="left" width="35%" height="10px">
                                &nbsp;
                            </td>
                            <td align="right" width="18%">
                                &nbsp;
                            </td>
                            <td align="left" width="29%">
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td align="right" class="td-bg">
                                Employee Details&nbsp;&nbsp;
                            </td>
                            <td align="left">
                                &nbsp;
                            </td>
                            <td align="right" class="td-bg">
                                Contact Details&nbsp;&nbsp;
                            </td>
                            <td align="left">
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
                                Emp Name:
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txt_EmpName" Width="80px" runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfv_EmpName" runat="server" ControlToValidate="txt_EmpName"
                                    Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                                <asp:TextBox ID="txt_Emp_MName" runat="server" Width="80px"></asp:TextBox>
                                <asp:TextBox ID="txt_Emp_LName" runat="server" Width="80px"></asp:TextBox>
                            </td>
                            <td align="right">
                                Email ID:
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txt_Email" runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfv_Email" runat="server" ControlToValidate="txt_Email"
                                    Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="rv_EmailID" runat="server" 
                                    ControlToValidate="txt_Email" Display="Dynamic" ErrorMessage="Invalid Email-ID" 
                                    ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                Emp Code:
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txt_EmpCode"   onkeyup="OneTextToOther();" runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfv_EmpCode" runat="server" ControlToValidate="txt_EmpCode"
                                    Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                            </td>
                            <td align="right">
                                Mobile:
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txt_Mobile"  onkeypress="return keyRestrict(event,'+-1234567890')" runat="server"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                Designation:
                            </td>
                            <td align="left">
                                <asp:DropDownList ID="ddl_Desig" runat="server">
                                </asp:DropDownList>
                                &nbsp;<asp:RequiredFieldValidator ID="rfv_Desig" runat="server" ControlToValidate="ddl_Desig"
                                    Display="Dynamic" ErrorMessage="*" InitialValue="0"></asp:RequiredFieldValidator></td>
                            <td align="right">
                                Landline No:
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txt_Contact" onkeypress="return keyRestrict(event,'+-1234567890')" runat="server"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                Department:
                            </td>
                            <td align="left">
                                <asp:DropDownList ID="ddl_Dept" runat="server">
                                </asp:DropDownList>
                                &nbsp;<asp:RequiredFieldValidator ID="rfv_Dept" runat="server" ControlToValidate="ddl_Dept"
                                    Display="Dynamic" ErrorMessage="*" InitialValue="0"></asp:RequiredFieldValidator></td>
                            <td align="right">
                                Extention:
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txt_Extn" onkeypress="return keyRestrict(event,'+-1234567890')" runat="server"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                Location:
                            </td>
                            <td align="left">
                                <asp:DropDownList ID="ddl_Loc" runat="server">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfv_Loc" runat="server" ControlToValidate="ddl_Loc"
                                    Display="Dynamic" ErrorMessage="*" InitialValue="0"></asp:RequiredFieldValidator>
                            </td>
                            <td align="right">
                                Other No:
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txt_Other"  onkeypress="return keyRestrict(event,'+-1234567890')" runat="server"></asp:TextBox>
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
                            <td align="left">
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td align="right" class="td-bg" width="18%">
                                Login Details&nbsp;&nbsp;
                            </td>
                            <td align="left" width="35%">
                                &nbsp;
                            </td>
                            <td align="right" width="18%">
                                &nbsp;
                            </td>
                            <td align="left" width="29%">
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td align="right" width="18%" height="15px">
                                &nbsp;
                            </td>
                            <td align="left" width="35%">
                                &nbsp;
                            </td>
                            <td align="right" width="18%">
                                &nbsp;
                            </td>
                            <td align="left" width="29%">
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td align="right" width="18%">
                                User Role:
                            </td>
                            <td align="left" width="35%">
                                <asp:DropDownList ID="ddl_Role" runat="server" Width="129px" 
                                    onchange="ValidateTextBox(txt);">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfv_UserName" runat="server" ControlToValidate="txt_UserName"
                                    Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                            </td>
                            <td align="right" width="18%">
                                &nbsp;
                            </td>
                            <td align="left" width="29%">
                                <asp:DropDownList ID="ddl_ViewRequest" runat="server" Visible="False">
                                    <asp:ListItem Selected="True" Value="UserID">Show only their own requests</asp:ListItem>
                                    <asp:ListItem Value="DeptID">Show all their Department requests</asp:ListItem>
                                    <asp:ListItem Value="All">Show All Requests</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                Login Name:
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txt_UserName"  runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddl_Role"
                                    Display="Dynamic" ErrorMessage="*" InitialValue="0"></asp:RequiredFieldValidator>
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
                                Password:
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txt_Pswd" runat="server" TextMode="Password"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfv_Pswd" runat="server" ControlToValidate="txt_Pswd"
                                    Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                            </td>
                            <td align="right">
                            </td>
                            <td align="left">
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                Confirm Password:
                            </td>
                            <td align="left">
                                <asp:TextBox ID="txt_ConfirmPswd" runat="server" TextMode="Password"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfv_ConfirmPswd" runat="server" ControlToValidate="txt_ConfirmPswd"
                                    Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                                <asp:CompareValidator ID="cv_ConfirmPswd" runat="server" BorderStyle="None" ControlToCompare="txt_Pswd"
                                    ControlToValidate="txt_ConfirmPswd" Display="Dynamic" ErrorMessage="* Password does not match"></asp:CompareValidator>
                            </td>
                            <td align="right">
                            </td>
                            <td align="left">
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
                            <td align="left" height="20px">
                                <asp:LinkButton ID="lbtn_Add" runat="server" BorderStyle="None" CssClass="lnkSubmit"
                                    OnClick="lbtn_Add_Click">Add</asp:LinkButton>
                                &nbsp;
                                <asp:LinkButton ID="lbtn_Update" runat="server" BorderStyle="None" CssClass="lnkSubmit"
                                    OnClick="lbtn_Update_Click">Update</asp:LinkButton>
                                &nbsp;&nbsp;<asp:LinkButton ID="lbtn_Cancel" runat="server" BorderStyle="None" CausesValidation="False"
                                    CssClass="lnkSubmit" OnClick="lbtn_Cancel_Click">Cancel</asp:LinkButton></td>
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
                <fieldset id="fldSetSearch" runat="server" >
                <legend class="Literal-text" id="Legend1" runat="server">
                    <asp:Literal ID="ltl_Head1" 
                        Text="Search User" runat="server"/></legend>
                <table style="width: 100%;" class="text-font" bgcolor="#E8E8E8">
                    <tr>
                        <td align="right" class="td-bg" width="18%">
                            User Info&nbsp;&nbsp;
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
                            Employee Name:
                        </td>
                        <td align="left">
                            <asp:TextBox ID="txt_SearchName" runat="server" AutoPostBack="True" 
                                MaxLength="150" ontextchanged="txt_SearchName_TextChanged" Width="200px"></asp:TextBox>
                            <cc2:AutoCompleteExtender ID="txt_SearchName_AutoCompleteExtender" 
                                runat="server" CompletionInterval="50" 
                                CompletionListHighlightedItemCssClass="HighlightRow" 
                                CompletionListItemCssClass="AutoSearchItem" DelimiterCharacters="" 
                                Enabled="True" MinimumPrefixLength="1" ServiceMethod="GetUserList" 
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
                            Employee Code:&nbsp;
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
                                onclick="lbtn_SearchCancel_Click">Cancel</asp:LinkButton>
                            &nbsp;&nbsp;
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
                <table style="width: 100%;" class="text-font">
                    <tr>
                        <td align="center" height="20px">
                            <asp:Label ID="lbl_Msg" runat="server" SkinID="RedLableSkin"></asp:Label>
                        </td>
                    </tr>
                    <tr id="btnfalse" runat="server">
                        <td align="left" height="25px">
                            &nbsp;<asp:LinkButton ID="lbtn_NewUser" runat="server" BorderStyle="None" CausesValidation="False"
                                CssClass="New-Button" Font-Bold="True" Height="20px" OnClick="lbtn_NewUser_Click"
                                Width="70px">&nbsp;&nbsp;New User</asp:LinkButton>&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:LinkButton ID="lbtn_SearchUser" runat="server" 
                                CausesValidation="False" CssClass="New-Button" Height="20px" 
                                onclick="lbtn_SearchUser_Click" Width="80px">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Search</asp:LinkButton>
                            &nbsp;&nbsp; &nbsp;
                            <asp:LinkButton ID="lbtn_DeleteUser" runat="server" CssClass="New-Button" Height="20px"
                                OnClick="lbtn_DeleteUser_Click" Width="80px">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Delete</asp:LinkButton>
                        </td>
                    </tr>
                    <tr>
                        <td height="20px" align="center" bgcolor="#719DDB">
                            <strong>User Details</strong>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <cc1:CoolGridView ID="gv_User" runat="server" AllowPaging="True" AllowSorting="True"
                                AutoGenerateColumns="False" DataKeyNames="UserID" HorizontalAlign="Left" OnRowCreated="gv_User_RowCreated1"
                                OnRowDataBound="gv_User_RowDataBound1" OnSorting="gv_User_Sorting1" PageSize="35"
                                Width="980px" Height="300px" OnRowDeleting="gv_User_RowDeleting1" 
                                OnSelectedIndexChanged="gv_User_SelectedIndexChanged1" 
                                onpageindexchanging="gv_User_PageIndexChanging">
                                <HeaderStyle BackColor="#1D5978" Font-Bold="False" Font-Size="13px" ForeColor="White"
                                    HorizontalAlign="Left" VerticalAlign="Middle" />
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
                                    <asp:BoundField HeaderText="UserID" DataField="UserID"></asp:BoundField>
                                    <asp:TemplateField HeaderText="Login Name" SortExpression="LoginName">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnk_LoginName" runat="server" ForeColor="#08088A" 
                                                Text='<%# Eval("LoginName") %>' onclick="lnk_LoginName_Click"></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <%--<asp:BoundField DataField="LoginName" HeaderText="Login Name" InsertVisible="False"
                                        ReadOnly="True" SortExpression="LoginName" />--%>
                                    <asp:BoundField DataField="CurrentPswd" HeaderText="Password" />
                                    <asp:BoundField DataField="RoleID" HeaderText="RoleID" />
                                    <asp:BoundField DataField="RoleName" HeaderText="Role" SortExpression="RoleName" />
                                    <asp:BoundField DataField="EmpCode" HeaderText="EmpCode" SortExpression="EmpCode" />
                                    <asp:BoundField DataField="EmpName1" HeaderText="Emp Name" SortExpression="EmpName" />
                                    <asp:BoundField DataField="DesigID" HeaderText="DesigID" />
                                    <asp:BoundField DataField="DesigName" HeaderText="Designation" SortExpression="DesigName" />
                                    <asp:BoundField DataField="DeptID" HeaderText="DeptID" />
                                    <asp:BoundField DataField="DeptName" HeaderText="Department" SortExpression="DeptName" />
                                    <asp:BoundField DataField="Mobile" HeaderText="Mobile" SortExpression="Mobile" />
                                    <asp:BoundField DataField="ContactNo" HeaderText="Contact No" SortExpression="ContactNo" />
                                    <asp:BoundField DataField="Extn" HeaderText="Extn" SortExpression="Extn" />
                                    <asp:BoundField DataField="EmailID" HeaderText="EmailID" SortExpression="EmailID" />
                                    <asp:BoundField DataField="OtherNo" HeaderText="Other No" SortExpression="OtherNo" />
                                    <asp:BoundField DataField="Status" HeaderText="Status" />
                                    <asp:ButtonField CommandName="Select" Text="Edit" />
                                    <asp:ButtonField CommandName="Delete" Text="Delete" />
                                    <asp:ButtonField CommandName="Delete" Text="Put In" />
                                    <asp:BoundField DataField="ViewRequest" HeaderText="ViewRequest" />
                                    <asp:BoundField DataField="LocID" HeaderText="LocID" />
                                    <asp:BoundField DataField="Person1MN" HeaderText="Person1MN" />
                                    <asp:BoundField DataField="Person1LN" HeaderText="Person1LN" />
                                    <asp:BoundField DataField="EmpName" HeaderText="EmpName" />
                                </Columns>
                                <BoundaryStyle BorderColor="Gray" BorderStyle="Solid" BorderWidth="1px" />
                            </cc1:CoolGridView>
                        </td>
                    </tr>
                </table>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="ddl_Role" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
<%--<asp:Content ID="Content3" ContentPlaceHolderID="cphAdminLeft" Runat="Server">

<%--<%@ Register Src="~/Admin/UserControls/ucAdmin.ascx" TagPrefix="my" TagName="uc" %>

</asp:Content>--%>     