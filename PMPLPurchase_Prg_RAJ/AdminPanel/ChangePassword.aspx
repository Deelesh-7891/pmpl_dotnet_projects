<%@ Page Language="C#" MasterPageFile= "~/AdminPanel/MasterPage.master" AutoEventWireup="true" CodeFile="ChangePassword.aspx.cs" Inherits="Admin_Masters_ItemMaster" Title="Admin: Stock Master" %>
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
                <legend id="ld" runat="server" class="Literal-text">Change Password.</legend>
            </fieldset></div>
        <table bgcolor="#E8E8E8" class="text-font" style="width:100%;">
            <tr>
                <td align="right" height="10px"></td>
                <td></td>
            </tr>
            <tr>
                <td align="right" style="font-size:15px;" width="40%">Old Password:</td>
                <td>
                    <asp:TextBox ID="txt_old" runat="server" CssClass="Dropdown" Height="40px" Width="250px" TextMode="Password"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txt_old" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td>&nbsp; </td>
            </tr>
            <tr>
                <td align="right" style="font-size:15px;">New Password:</td>
                <td>
                  <asp:TextBox ID="txt_New" runat="server" CssClass="Dropdown" Height="40px" Width="250px" TextMode="Password"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfv_qty" runat="server" ControlToValidate="txt_New" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                </td>
            </tr>

             <tr>
                <td>&nbsp; </td>
            </tr>
            <tr>
                <td align="right" style="font-size:15px;">Confirm Password:</td>
                <td>
                  <asp:TextBox ID="txt_confirm" runat="server" CssClass="Dropdown" Height="40px" Width="250px" TextMode="Password"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txt_confirm" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                </td>
            </tr>

            <tr>
                <td>&nbsp; </td>
            </tr>

            <tr>
                <td>&nbsp; </td>
                <td>
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    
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
         
            <tr>
                <td>&nbsp;</td>
            </tr>
          
            <tr>
                <td height="5px"></td>
            </tr>
            <tr>
                <td>
                    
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